#!/usr/bin/env python3
"""
Raspberry Pi Client for Voting System
This script demonstrates how to interact with the ASP.NET Core API
"""

import requests
import json
import hashlib
from typing import Dict, List, Optional

# Configuration
API_BASE_URL = "http://localhost:8080/api/voting"  # Change to your server IP if needed
# For example, if your server is at 192.168.1.100:8080:
# API_BASE_URL = "http://192.168.1.100:8080/api/voting"


def hash_egn(egn: str) -> str:
    """
    Hash an EGN (Bulgarian ID number) using SHA256.
    
    Args:
        egn: The EGN string to hash
        
    Returns:
        SHA256 hash as hexadecimal string (64 characters)
    """
    return hashlib.sha256(egn.encode('utf-8')).hexdigest()


def get_voting_options() -> Optional[List[Dict]]:
    """
    Get all active voting options from the API.
    
    Returns:
        List of voting options or None if error
    """
    try:
        url = f"{API_BASE_URL}/options"
        response = requests.get(url, timeout=5)
        response.raise_for_status()
        return response.json()
    except requests.exceptions.RequestException as e:
        print(f"Error getting voting options: {e}")
        return None


def check_voting_status(hashed_egn: str) -> Optional[Dict]:
    """
    Check if a voter has voted and get available voting options.
    
    Args:
        hashed_egn: SHA256 hash of the voter's EGN
        
    Returns:
        Dictionary with 'hasVoted' and 'votingOptions' or None if error
    """
    try:
        url = f"{API_BASE_URL}/check-status"
        payload = {
            "hashedEGN": hashed_egn
        }
        headers = {
            "Content-Type": "application/json"
        }
        
        response = requests.post(url, json=payload, headers=headers, timeout=5)
        response.raise_for_status()
        return response.json()
    except requests.exceptions.RequestException as e:
        print(f"Error checking voting status: {e}")
        if hasattr(e.response, 'text'):
            print(f"Response: {e.response.text}")
        return None


def submit_vote(hashed_egn: str, voting_option_id: int) -> Optional[Dict]:
    """
    Submit a vote for a specific voting option.
    
    Args:
        hashed_egn: SHA256 hash of the voter's EGN
        voting_option_id: ID of the voting option to vote for
        
    Returns:
        Dictionary with 'success' and 'message' or None if error
    """
    try:
        url = f"{API_BASE_URL}/submit"
        payload = {
            "hashedEGN": hashed_egn,
            "votingOptionId": voting_option_id
        }
        headers = {
            "Content-Type": "application/json"
        }
        
        response = requests.post(url, json=payload, headers=headers, timeout=5)
        response.raise_for_status()
        return response.json()
    except requests.exceptions.RequestException as e:
        print(f"Error submitting vote: {e}")
        if hasattr(e.response, 'text'):
            print(f"Response: {e.response.text}")
        return None


def main():
    """Example usage of the API client"""
    
    print("=== Voting System API Client ===\n")
    
    # Example: Get all voting options
    print("1. Getting voting options...")
    options = get_voting_options()
    if options:
        print(f"Found {len(options)} voting option(s):")
        for option in options:
            print(f"  - ID: {option['id']}, Title: {option['title']}")
            if option.get('description'):
                print(f"    Description: {option['description']}")
    else:
        print("Failed to get voting options")
        return
    
    print("\n" + "="*50 + "\n")
    
    # Example: Check voting status
    # Replace with actual EGN (will be hashed)
    example_egn = "1234567890"  # Replace with actual EGN
    hashed_egn = hash_egn(example_egn)
    print(f"2. Checking voting status for EGN hash: {hashed_egn[:16]}...")
    
    status = check_voting_status(hashed_egn)
    if status:
        print(f"Has voted: {status.get('hasVoted', False)}")
        print(f"Available options: {len(status.get('votingOptions', []))}")
    else:
        print("Failed to check voting status")
        return
    
    print("\n" + "="*50 + "\n")
    
    # Example: Submit a vote (only if not already voted)
    if options and not status.get('hasVoted', True):
        voting_option_id = options[0]['id']  # Vote for first option
        print(f"3. Submitting vote for option ID: {voting_option_id}...")
        
        result = submit_vote(hashed_egn, voting_option_id)
        if result:
            print(f"Success: {result.get('success', False)}")
            print(f"Message: {result.get('message', '')}")
        else:
            print("Failed to submit vote")
    else:
        print("3. Skipping vote submission (already voted or no options)")
    
    print("\n" + "="*50 + "\n")
    print("Done!")


if __name__ == "__main__":
    main()

