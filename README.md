# 🐔 SalmoGuard AI

**AI-Powered Poultry Health Monitoring for Early Detection of Vent Abnormalities**

SalmoGuard AI is an intelligent poultry health monitoring platform designed to assist farmers, poultry producers, veterinarians, and researchers in identifying chickens that may exhibit abnormal vent (cloaca) conditions associated with potential disease risks such as *Salmonella* infection.

By combining modern web technologies, computer vision, and deep learning, SalmoGuard AI enables rapid image-based screening of poultry flocks, helping reduce manual inspection efforts and supporting proactive disease management.

---

## 🚀 Project Overview

Poultry health directly impacts food safety, farm productivity, and animal welfare. Detecting infected or unhealthy birds in large commercial farms is often labor-intensive and difficult to perform consistently.

SalmoGuard AI addresses this challenge through an AI-assisted image analysis workflow:

1. Upload a chicken vent image.
2. AI analyzes the image using a trained deep learning model.
3. The system predicts whether the vent appears healthy or abnormal.
4. Confidence scores and recommendations are generated instantly.
5. High-risk detections automatically trigger alerts for review.

The platform provides a centralized dashboard for monitoring flock health trends and maintaining historical analysis records.

---

## ✨ Key Features

### 🔐 Secure Authentication

* User Registration
* Login with JWT Authentication
* Protected API Endpoints
* User Profile Management

### 🧠 AI-Powered Detection

* Chicken vent image analysis
* Deep Learning classification
* Confidence scoring
* Automated recommendations

### 📤 Image Upload Module

* Drag-and-drop upload
* Image preview
* JPG, PNG, WEBP support
* Fast image processing

### 📊 Smart Dashboard

* Total Images Analyzed
* Healthy Bird Count
* Abnormal Bird Count
* Pending Reviews
* Recent Predictions

### 🚨 Automated Alert System

Alerts are automatically generated when:

* Prediction = **Abnormal Vent**
* Confidence Score > **80%**

This helps farmers quickly identify birds requiring further inspection.

### 📜 Analysis History

* Search predictions
* Filter records
* View previous analyses
* Track health trends over time

### 📱 Responsive Design

* Mobile-friendly
* Tablet-friendly
* Desktop optimized

---

## 🏗️ System Architecture

```text
User
 │
 ▼
Frontend (HTML + Tailwind + JavaScript)
 │
 ▼
ASP.NET Core Web API (.NET 8)
 │
 ├── PostgreSQL Database
 │
 └── FastAPI AI Service
          │
          ▼
     MobileNetV3 / ResNet50
```

---

## 🛠️ Technology Stack

### Frontend

* HTML5
* Tailwind CSS
* JavaScript (ES6+)

### Backend

* ASP.NET Core Web API (.NET 8)
* Entity Framework Core
* JWT Authentication

### Database

* PostgreSQL

### AI Service

* Python
* FastAPI
* TensorFlow / PyTorch
* MobileNetV3
* ResNet50

### Deployment

* Docker
* Docker Compose
* Nginx (Optional)

---

## 📂 Database Structure

### Users

| Column       | Type      |
| ------------ | --------- |
| Id           | UUID      |
| Name         | VARCHAR   |
| Email        | VARCHAR   |
| PasswordHash | TEXT      |
| CreatedAt    | TIMESTAMP |

### Images

| Column     | Type      |
| ---------- | --------- |
| Id         | UUID      |
| UserId     | UUID      |
| ImageUrl   | TEXT      |
| UploadedAt | TIMESTAMP |

### Predictions

| Column         | Type      |
| -------------- | --------- |
| Id             | UUID      |
| ImageId        | UUID      |
| Prediction     | VARCHAR   |
| Confidence     | DECIMAL   |
| Recommendation | TEXT      |
| CreatedAt      | TIMESTAMP |

### Alerts

| Column       | Type      |
| ------------ | --------- |
| Id           | UUID      |
| PredictionId | UUID      |
| AlertType    | VARCHAR   |
| Status       | VARCHAR   |
| CreatedAt    | TIMESTAMP |

---

## 🔍 Sample AI Response

```json
{
  "prediction": "Healthy",
  "confidence": 96.5,
  "recommendation": "No action required"
}
```

```json
{
  "prediction": "Abnormal Vent",
  "confidence": 92.3,
  "recommendation": "Isolate bird and inspect further"
}
```

---

## 🎯 Use Cases

### Poultry Farms

Monitor flock health efficiently and identify birds requiring isolation.

### Veterinary Support

Assist veterinarians with preliminary image-based screening.

### Research Institutions

Support poultry disease research and dataset validation.

### Food Safety Programs

Contribute to reducing disease transmission risks throughout the poultry supply chain.

---

## 📈 Future Enhancements

* Multi-class disease classification
* Real-time CCTV integration
* Mobile application
* Batch image processing
* Flock-level analytics
* Heatmap visualization
* Explainable AI (XAI)
* Automated reporting
* Cloud deployment
* IoT sensor integration

---

## ⚠️ Disclaimer

SalmoGuard AI is intended as a decision-support tool and does not replace professional veterinary diagnosis. Predictions should be used to assist poultry health management and should be verified by qualified experts when necessary.

---

## 🤝 Contributing

Contributions, feature requests, and improvements are welcome.

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Open a Pull Request

---

## 📜 License

This project is released under the MIT License.

---

## 🌱 Vision

**Healthy Birds. Safer Food. Smarter Farming.**

SalmoGuard AI aims to make poultry health monitoring faster, more accessible, and more intelligent through the power of artificial intelligence and computer vision.

project demo link : https://whale-size-55858216.figma.site/
