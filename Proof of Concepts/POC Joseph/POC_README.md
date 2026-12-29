*Install the dependencies usining "pip install -r requirements.txt" (Bash)
    *venv not included to avoid messing up actual project. Just needs:
    pip install numpy
    pip install opencv-python

Run the program.

Note: Depending on your setup, the webcam might not be found. Here is how to fix it:
    On line 28 of aruco.py change the VideoCapture parameter to either 0, 1, 2, ..., etc.
    until you find the index of your webcam. In most cases it is 0 or 1.
    "cap = cv2.VideoCapture(0)"

If you have your own ArUco markers make sure to use the ArUco Original type, or you can
change the selected dictionary on line 24
"dictionary = cv2.aruco.getPredefinedDictionary(cv2.aruco.DICT_ARUCO_ORIGINAL)"