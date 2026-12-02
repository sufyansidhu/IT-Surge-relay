# IT-Surge Desk Relay Server

Zero-Knowledge End-to-End Encrypted WebSocket Relay Server for **IT-Surge Desk** (by **IT-Surgeons**).

## Deploy on Render.com (Docker)

1. Upload all files in this folder to a new GitHub repository.
2. In Render Dashboard, click **New +** -> **Web Service** and connect that GitHub repository.
3. Choose:
   - **Language / Runtime:** `Docker`
   - **Region:** `Singapore` (or nearest region)
   - **Instance Type:** `Free`
   - **Health Check Path:** `/health`
4. Click **Deploy Web Service**.
5. Once live, open `https://<your-service-name>.onrender.com/health` to confirm `{"status":"Healthy"}`.
