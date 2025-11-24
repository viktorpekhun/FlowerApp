import tensorflow as tf
import os
from tensorflow.keras.models import load_model
from tensorflow.keras.layers import DepthwiseConv2D

IMG_SIZE = 224
LABELS_PATH = 'settings/labels.txt'

class FixedDepthwiseConv2D(DepthwiseConv2D):
    def __init__(self, **kwargs):
        kwargs.pop('groups', None)
        super().__init__(**kwargs)

def load_flower_model(model_path):
    print(f"Loading model from: {model_path}")
    if not os.path.exists(model_path):
        raise FileNotFoundError(f"Model file not found at {model_path}")
    return load_model(model_path, custom_objects={'DepthwiseConv2D': FixedDepthwiseConv2D})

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