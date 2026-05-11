from ultralytics import YOLO
import cv2

model = YOLO("helmet_model.pt")

def detect_helmet(frame):

    results = model(frame)

    no_helmet_detected = False

    for r in results:
        for box in r.boxes:

            cls = int(box.cls[0])

            # example class ids
            # 0 = helmet
            # 1 = no helmet

            if cls == 1:
                no_helmet_detected = True

    return no_helmet_detected