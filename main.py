import socket
import json


def handle_request(data):
    try:
        # Parse and process the received data
        game_data = json.loads(data)
        game_data["message"] = "Data received successfully"

        # You can modify the game_data further here based on your logic
        return json.dumps(game_data)

    except json.JSONDecodeError:
        return json.dumps({"error": "Invalid JSON data received"})
    except Exception as e:
        return json.dumps({"error": str(e)})


# Set up server
server_socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
server_socket.bind(("127.0.0.1", 65432))  # Localhost, Port 65432
server_socket.listen(5)  # Allow up to 5 clients to wait for a connection
print("Python server is waiting for connection...")

while True:
    try:
        conn, addr = server_socket.accept()
        print(f"Connected by {addr}")

        data = conn.recv(1024).decode()
        if not data:
            print(f"Connection closed by {addr}")
            conn.close()
            continue  # Move to the next connection

        print(f"Received data: {data}")
        response = handle_request(data)

        conn.sendall(response.encode())  # Send response to Unity
        conn.close()

    except Exception as e:
        print(f"Error during communication: {e}")
        continue  # Allow server to continue accepting new connections
