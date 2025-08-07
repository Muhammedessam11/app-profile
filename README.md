# Form Submission App (ASP.NET Core)

A simple web application built with **ASP.NET Core** that displays personal profile information including your name, experience, and social media links.

## 🧾 Features

- Full Name
- Experience summary
- GitHub and LinkedIn links

---

## 📂 Project Structure

form-submission-app/
├── Dockerfile
├── ProfileApp.csproj
├── Program.cs

## 🛠️ Prerequisites

- Docker installed

---

## 🚀 How to Run the App (Docker)

1. **Build the Docker image:**

```bash
docker build -t image-name .
```

2. **RUN Container :**

```bash
docker run -d -p 8000:8000 image-name
```

## Example Request

```
GET http://<your-public-ip>:8000
```

## Note

If you are running this on an AWS EC2 instance, make sure to open **port 8000** in your EC2 instance's **Security Group** settings to allow external traffic.