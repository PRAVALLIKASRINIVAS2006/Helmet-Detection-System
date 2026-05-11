import cv2
from flask import Flask, jsonify
from helmet_detection import detect_helmet
from number_plate_ocr import extract_number_plate

app = Flask(__name__)

video = cv2.VideoCapture("traffic.mp4")

@app.route('/helmet-violation')

def helmet_violation():

    ret, frame = video.read()

    if not ret:
        return jsonify({"violation":False})

    violation = detect_helmet(frame)

    if violation:

        plate = extract_number_plate(frame)

        return jsonify({

            "violation":True,
            "vehicleNumber":plate

        })

    return jsonify({"violation":False})


if __name__ == "__main__":
    app.run(port=5002)