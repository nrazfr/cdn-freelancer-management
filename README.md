# 🧑‍💻 Freelancer Management System

A full-stack web application for managing freelancers, built with **ASP.NET Core** (backend) and **Next.js + Tailwind CSS** (frontend). 
It supports creating, editing, archiving, unarchiving, searching, and deleting freelancer profiles — complete with skillsets and hobbies.

## 📁 Project Structure
Freelancer-Management/ 
├── .vscode/ # Dev environment settings 
├── BE/ # ASP.NET Core backend 
├── fe/ # Next.js frontend 
├── FreelancerApi.Tests/ # Backend unit tests 
└── Freelancer-Management.sln

## 🚀 Getting Started

### 

```bash
🔧 Backend Setup
cd BE
dotnet run --project API

🎨 Frontend Setup
cd fe
npm install
npm run dev

Create a .env.local file in fe/ with:
NEXT_PUBLIC_API_URL=http://localhost:5228

🧪 Running Tests
cd FreelancerApi.Tests
dotnet test

📚 API Documentation
http://localhost:5228/swagger

✨ Features
-Full CRUD for freelancers
-Archive/unarchive via PATCH
-Edit flow via PUT with proper collection syncing
-Paginated and searchable list view
-Responsive UI with Tailwind CSS
-Environment-based API configuration

📌 Notes
-Skillsets and hobbies are synced manually in the backend to reflect exact frontend edits
-Archive status is preserved during updates
-Designed for clarity, maintainability, and real-world modeling

