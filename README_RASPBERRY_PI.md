# Raspberry Pi Integration Guide

This guide explains how to send and fetch data from the ASP.NET Core voting API using a Raspberry Pi.

## API Endpoints

### 1. Get Voting Options (GET)
```
GET http://your-server:8080/api/voting/options
```

**Response:**
```json
[
  {
    "id": 1,
    "title": "Option 1",
    "description": "First voting option"
  },
  {
    "id": 2,
    "title": "Option 2",
    "description": "Second voting option"
  }
]
```

### 2. Check Voting Status (POST)
```
POST http://your-server:8080/api/voting/check-status
Content-Type: application/json

{
  "hashedEGN": "sha256_hash_here"
}
```

**Response:**
```json
{
  "hasVoted": false,
  "votingOptions": [
    {
      "id": 1,
      "title": "Option 1",
      "description": "First voting option"
    }
  ]
}
```

### 3. Submit Vote (POST)
```
POST http://your-server:8080/api/voting/submit
Content-Type: application/json

{
  "hashedEGN": "sha256_hash_here",
  "votingOptionId": 1
}
```

**Response:**
```json
{
  "success": true,
  "message": "Vote submitted successfully"
}
```

## Python Examples

### Basic Example (using requests library)

```python
import requests
import hashlib

# Server URL (change to your server's IP)
SERVER_URL = "http://192.168.1.100:8080"

# Hash EGN
egn = "1234567890"
hashed_egn = hashlib.sha256(egn.encode('utf-8')).hexdigest()

# Get options
response = requests.get(f"{SERVER_URL}/api/voting/options")
options = response.json()

# Submit vote
response = requests.post(
    f"{SERVER_URL}/api/voting/submit",
    json={
        "hashedEGN": hashed_egn,
        "votingOptionId": options[0]['id']
    },
    headers={"Content-Type": "application/json"}
)
result = response.json()
```

### Using curl (for testing)

```bash
# Get voting options
curl http://localhost:8080/api/voting/options

# Check status
curl -X POST http://localhost:8080/api/voting/check-status \
  -H "Content-Type: application/json" \
  -d '{"hashedEGN":"your_sha256_hash_here"}'

# Submit vote
curl -X POST http://localhost:8080/api/voting/submit \
  -H "Content-Type: application/json" \
  -d '{"hashedEGN":"your_sha256_hash_here","votingOptionId":1}'
```

## EGN Hashing

The API requires a SHA256 hash of the EGN (Bulgarian ID number). The hash must be:
- 64 hexadecimal characters
- Lowercase or uppercase (both accepted)

**Python example:**
```python
import hashlib

egn = "1234567890"
hashed_egn = hashlib.sha256(egn.encode('utf-8')).hexdigest()
# Result: 64-character hex string
```

## Error Handling

All endpoints return standard HTTP status codes:
- `200 OK` - Success
- `400 Bad Request` - Invalid input (check error message)
- `500 Internal Server Error` - Server error

Error responses include a message:
```json
{
  "error": "Invalid SHA256 hash format"
}
```

or for vote submission:
```json
{
  "success": false,
  "message": "You have already voted for this option"
}
```

## Network Configuration

1. **Find your server's IP address:**
   ```bash
   # On the server
   hostname -I
   # or
   ip addr show
   ```

2. **Update the SERVER_URL in your Python script:**
   ```python
   SERVER_URL = "http://192.168.1.100:8080"  # Replace with actual IP
   ```

3. **Ensure firewall allows port 8080:**
   ```bash
   # On the server
   sudo ufw allow 8080
   ```

## Installation on Raspberry Pi

```bash
# Install Python requests library
pip3 install requests

# Or using apt
sudo apt-get install python3-requests
```

## Complete Example Files

- `raspberry_pi_client.py` - Full-featured client with error handling
- `raspberry_pi_example.py` - Simple minimal example

Run with:
```bash
python3 raspberry_pi_client.py
```

