import cv2
import easyocr

reader = easyocr.Reader(['en'])

def extract_number_plate(image):

    result = reader.readtext(image)

    for detection in result:

        text = detection[1]

        if len(text) >= 6:
            return text

    return None