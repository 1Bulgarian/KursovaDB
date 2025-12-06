#!/usr/bin/env python3
"""
Simple Raspberry Pi Example - Voting System
Minimal example showing how to interact with the API
"""

import requests
import hashlib

# Change this to your server's IP address
SERVER_URL = "http://localhost:8080"  # or "http://192.168.1.100:8080"

# Example EGN (replace with actual EGN from card reader or input)
egn = "1234567890"

# Hash the EGN using SHA256
hashed_egn = hashlib.sha256(egn.encode('utf-8')).hexdigest()
print(f"Hashed EGN: {hashed_egn}")

# 1. Get available voting options
print("\n1. Getting voting options...")
response = requests.get(f"{SERVER_URL}/api/voting/options")
if response.status_code == 200:
    options = response.json()
    print(f"Found {len(options)} option(s):")
    for opt in options:
        print(f"  - {opt['title']} (ID: {opt['id']})")
else:
    print(f"Error: {response.status_code}")
    print(response.text)

# 2. Check voting status
print("\n2. Checking voting status...")
response = requests.post(
    f"{SERVER_URL}/api/voting/check-status",
    json={"hashedEGN": hashed_egn},
    headers={"Content-Type": "application/json"}
)
if response.status_code == 200:
    status = response.json()
    print(f"Has voted: {status['hasVoted']}")
    print(f"Available options: {len(status['votingOptions'])}")
else:
    print(f"Error: {response.status_code}")
    print(response.text)

# 3. Submit a vote (if options exist and not voted)
if options and not status.get('hasVoted', True):
    print("\n3. Submitting vote...")
    option_id = options[0]['id']  # Vote for first option
    
    response = requests.post(
        f"{SERVER_URL}/api/voting/submit",
        json={
            "hashedEGN": hashed_egn,
            "votingOptionId": option_id
        },
        headers={"Content-Type": "application/json"}
    )
    
    if response.status_code == 200:
        result = response.json()
        print(f"Success: {result['success']}")
        print(f"Message: {result['message']}")
    else:
        print(f"Error: {response.status_code}")
        print(response.text)

