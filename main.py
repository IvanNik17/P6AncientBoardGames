import socket
import json
import threading
from llama_cpp import Llama  # Import the correct class directly
import os

# Set up logging to get more insight
import logging

logging.basicConfig(level=logging.DEBUG)

# Try to load the model
try:
    logging.debug("Starting model loading...")
    model_path = "C:\\Users\\acroh\\Downloads\\DeepSeek-R1-Q4_K_M-00001-of-00009.gguf"

    if not os.path.exists(model_path):
        raise FileNotFoundError(f"Model file not found at {model_path}")

    # Use the correct class for loading the model
    llama = Llama(model_path, verbose=True)  # Correct usage of the Llama class
    output = llama("Say hello world", max_tokens=10)
    print(output)

except Exception as e:
    logging.error(f"An error occurred: {e}")


def handle_request(data):
    # Modify or process the received data
    game_data = json.loads(data)
    game_data["message"] = "Data received successfully"
    return json.dumps(game_data)


def run_server():
    # Set up server
    server_socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)

    try:
        server_socket.bind(("127.0.0.1", 65432))  # Localhost, Port 65432
        server_socket.listen(1)
        print("Python server is waiting for connection...")
    except socket.error as e:
        print(f"Error binding to port: {e}")
        return

    while True:
        # Wait for a client to connect
        print("Waiting for client connection...")
        conn, addr = server_socket.accept()
        print(f"Connected by {addr}")

        while True:
            try:
                # Wait for data from the client
                data = conn.recv(1024).decode()

                # If no data received, continue to wait for data
                if not data:
                    print("No data received. Waiting for new data...")
                    continue  # Keep waiting for new data

                print("Received:", data)
                response = handle_request(data)

                # Send response to Unity
                conn.sendall(response.encode())
            except (socket.error, Exception) as e:
                print(f"Error during communication: {e}")
                break  # Break out of the inner loop if an error occurs

        # Close the connection after communication is done
        conn.close()
        print("Waiting for new client connection...")

    # This code will never be reached as the outer loop runs forever
    server_socket.close()


def start_server():
    # Start the server in a new thread
    server_thread = threading.Thread(target=run_server)
    server_thread.daemon = True  # Make sure the server thread stops when the program exits
    server_thread.start()


if __name__ == "__main__":
    start_server()
    print("Server is running in the background, waiting for connections...")

    try:
        while True:
            pass  # Keep the main thread alive so the server keeps running
    except KeyboardInterrupt:
        print("Server stopped.")
