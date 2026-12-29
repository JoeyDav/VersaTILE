from inference_sdk import InferenceHTTPClient, InferenceConfiguration
import numpy as np
import cv2

CLIENT = InferenceHTTPClient(
    api_url="https://serverless.roboflow.com",
    api_key="pXo5xajDg4DGy05sMNdW"
).configure(InferenceConfiguration(
    api_key_transport="header"  # header-based auth (inference v1.5.0+)
))

result = CLIENT.infer("/home/jb32004/yolo_testing/test1.png", model_id="shape_classifier_5_shapes/2")

print('Number of detections:', len(result['predictions']))

for prediction in result['predictions']:
    print(
        f"Class: {prediction['class']}"
        f" | Confidence: {prediction['confidence']:.2%}"
        f" | x: {prediction['x']}"
        f" | y: {prediction['y']}"
        f" | width: {prediction['width']}"
        f" | height: {prediction['height']}"
    )

#remove larger shape detections
width_arr = np.array([prediction['width'] for prediction in result['predictions']])
width_median = np.median(width_arr)
width_q1 = np.quantile(width_arr, 0.25)
width_q3 = np.quantile(width_arr, 0.75)
width_iqr = width_q3 - width_q1

size_filtered_predictions = [prediction for prediction in result['predictions']
                              if ((prediction['width'] < width_q3 + width_iqr * 3) and
                                   (prediction['width'] > width_q1 - width_iqr * 3))]

for prediction in result['predictions']:
    print(
        f"Class: {prediction['class']}"
        f" | Confidence: {prediction['confidence']:.2%}"
        f" | x: {prediction['x']}"
        f" | y: {prediction['y']}"
        f" | width: {prediction['width']}"
        f" | height: {prediction['height']}"
    )

#convert the positions of the predictions of square tiles into smaller coordinates
#only works for square tiles
def convert_predictions_coords(predictions):

    #empty case
    if len(predictions) == 0:
        return np.zeros((0, 0), dtype=int)

    predictions = [p for p in predictions if p['class'] == 'square']  

    #fill a dict with the pairs of mean(similar x values): similar x values
    x_dict = {}
    width_median = np.median(np.array([prediction['width'] for prediction in predictions]))
    
    for prediction in predictions:
        pred_x = prediction['x']
        if len(x_dict) == 0:
            x_dict[pred_x] = [pred_x]
        else:
            matched_x = None
            tolerance = width_median * 0.2
            for x in x_dict.keys():
                if (pred_x < x + tolerance and pred_x > x - tolerance):
                    matched_x = x
                    break
            if matched_x:
                values = x_dict.pop(x)
                values.append(pred_x)
                x_dict[np.mean(values)] = values
            else:
                x_dict[pred_x] = [pred_x]
        # print('x_dict', x_dict) #error checking

    # create a dict that converts the average positions to coordinates 
    # this uses the median width of the tile and uses it to consider gaps in between tiles
    # ex. {250:0, 500:1, 1000:3, 1250:4}
    x_dict = dict(sorted(x_dict.items()))
    x_pos_coords = {}
    x_coord = 0
    prev_x_pos = None
    

    for x_pos in x_dict.keys():
        if len(x_pos_coords) == 0:
            x_pos_coords[x_pos] = x_coord
            prev_x_pos = x_pos
        else: 
            tolerance = width_median * 0.2
            while prev_x_pos + width_median * x_coord < x_pos - tolerance:
                x_coord +=1
                prev_x_pos +=width_median 
            
            x_pos_coords[x_pos] = x_coord
            prev_x_pos = x_pos
            x_coord += 1
        #print('x_pos_coords', x_pos_coords)    #error checking

    # create a final dict that maps the actual x positions of each prediction and
    # maps them to the x coord associated with the mean value of the simmilar x coords
    x_real_pos_coords = {}

    for key, value in x_dict.items():
        for real_pos in value:
            x_real_pos_coords[real_pos] = x_pos_coords[key]

    #print(x_real_pos_coords)   #error checking

    #repeat the same steps with y values

    #fill a dict with the pairs of mean(similar y values): similar y values
    y_dict = {}
    height_median = np.median(np.array([prediction['height'] for prediction in predictions]))

    for prediction in predictions:
        pred_y = prediction['y']
        if len(y_dict) == 0:
            y_dict[pred_y] = [pred_y]
        else:
            matched_y = None
            tolerance = height_median * 0.2
            for y in y_dict.keys():
                if (pred_y < y + tolerance and pred_y > y - tolerance):
                    matched_y = y
                    break
            if matched_y:
                values = y_dict.pop(matched_y)
                values.append(pred_y)
                y_dict[np.mean(values)] = values
            else:
                y_dict[pred_y] = [pred_y]
        #print('y_dict', y_dict) #error checking

    # create a dict that converts the average positions to coordinates 
    y_dict = dict(sorted(y_dict.items()))
    y_pos_coords = {}
    y_coord = 0
    prev_y_pos = None

    for y_pos in y_dict.keys():
        if len(y_pos_coords) == 0:
            y_pos_coords[y_pos] = y_coord
            prev_y_pos = y_pos
        else: 
            tolerance = height_median * 0.2
            while prev_y_pos + height_median < y_pos - tolerance:
                y_coord += 1
                prev_y_pos += height_median
            
            y_coord += 1  # Move to next grid block
            y_pos_coords[y_pos] = y_coord
            prev_y_pos = y_pos
        
        #print('y_pos_coords', y_pos_coords) #error checking

    # create a final dict that maps the actual y positions of each prediction and
    # maps them to the y coord associated with the mean value of the simmilar y coords
    y_real_pos_coords = {}

    for key, value in y_dict.items():
        for real_pos in value:
            y_real_pos_coords[real_pos] = y_pos_coords[key]

    #print("y_real_pos_coords:", y_real_pos_coords)  #error checking

    # a digital representaion of the board that symbolizes the existance of a tile as 1
    # this could later be altered to represent the 'type' of tile as a different symbol
    board_representaion = np.zeros((y_coord + 1, x_coord + 1), dtype=int)

    for prediction in predictions:
        pred_x_coord = x_real_pos_coords[prediction['x']]
        pred_y_coord = y_real_pos_coords[prediction['y']]
        board_representaion[pred_y_coord][pred_x_coord] = 1

    return board_representaion

# print(convert_predictions_coords(result['predictions']))

cap = cv2.VideoCapture(0, cv2.CAP_V4L2)
cap.set(cv2.CAP_PROP_FOURCC, cv2.VideoWriter_fourcc('M', 'J', 'P', 'G'))
cap.set(cv2.CAP_PROP_FRAME_WIDTH, 640)
cap.set(cv2.CAP_PROP_FRAME_HEIGHT, 480)

if not cap.isOpened():
    print("Could not open camera")
    exit()


while True:

    ret, frame = cap.read()

    if not ret:
        print("Could not read frame")
        break

    result = CLIENT.infer(
        frame,
        model_id="shape_classifier_5_shapes/2"
    )

    predictions = result.get('predictions', [])

    board = convert_predictions_coords(predictions)

    print(board)


    for prediction in predictions:

        x = int(prediction['x'])
        y = int(prediction['y'])
        width = int(prediction['width'])
        height = int(prediction['height'])

        x1 = int(x - width / 2)
        y1 = int(y - height / 2)
        x2 = int(x + width / 2)
        y2 = int(y + height / 2)

        cv2.rectangle(
            frame,
            (x1, y1),
            (x2, y2),
            (0, 255, 0),
            2
        )

        cv2.putText(
            frame,
            prediction['class'],
            (x1, y1 - 10),
            cv2.FONT_HERSHEY_SIMPLEX,
            0.5,
            (0, 255, 0),
            2
        )

    cv2.imshow("Shape Detection", frame)

    # Press Q to quit
    if cv2.waitKey(1) & 0xFF == ord('q'):
        break


cap.release()
cv2.destroyAllWindows()