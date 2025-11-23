import tensorflow as tf
import os

IMG_SIZE = 224
LABELS_PATH = 'settings/labels.txt'


def load_labels():
    if not os.path.exists(LABELS_PATH):
        print(f"Warning: File {LABELS_PATH} not found.")
        return ["Unknown"] * 5

    with open(LABELS_PATH, 'r') as f:
        return [line.strip() for line in f.readlines()]


def prepare_image(image_bytes):
    img = tf.io.decode_image(image_bytes, channels=3, expand_animations=False)
    img = tf.image.resize_with_pad(img, IMG_SIZE, IMG_SIZE)
    img = img / 255.0
    img = tf.expand_dims(img, axis=0)

    return img