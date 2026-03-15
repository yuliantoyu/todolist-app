# TodoList App

Full-stack TodoList application with .NET 8 API backend and Vue.js frontend.

## 🏗️ Architecture

```
┌─────────────────┐         ┌─────────────────┐         ┌─────────────────┐
│  Vue.js 3       │  HTTP   │  .NET 8 API     │  SQL    │  MySQL 8.0      │
│  (Frontend)     │ ──────> │  (Backend)      │ ──────> │  (Database)     │
└─────────────────┘         └─────────────────┘         └─────────────────┘
```

## 🚀 Features

- ✅ Create, Read, Update, Delete (CRUD) todos
- ✅ Toggle completion status
- ✅ Responsive UI
- ✅ RESTful API
- ✅ Swagger documentation

## 📁 Project Structure

```
todolist-app/
├── backend/           # .NET 8 API
│   ├── Controllers/
│   ├── Models/
│   ├── Services/
│   ├── Program.cs
│   └── Dockerfile
├── frontend/          # Vue.js 3 + Vite
│   ├── src/
│   │   ├── views/
│   │   ├── router/
│   │   └── App.vue
│   └── Dockerfile
└── README.md
```

## 🛠️ Tech Stack

### Backend
- .NET 8
- Dapper (ORM)
- MySQL Connector

### Frontend
- Vue 3
- Vite
- Vue Router
- Axios

### Database
- MySQL 8.0

## 🐳 Docker

### Backend
```bash
cd backend
docker compose up -d
```

### Frontend
```bash
cd frontend
docker compose up -d
```

## 📡 API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/todos` | Get all todos |
| GET | `/api/todos/{id}` | Get todo by id |
| POST | `/api/todos` | Create new todo |
| PUT | `/api/todos/{id}` | Update todo |
| DELETE | `/api/todos/{id}` | Delete todo |
| PATCH | `/api/todos/{id}/toggle` | Toggle completion |

## 🔧 Database Schema

```sql
CREATE TABLE todos (
    id INT AUTO_INCREMENT PRIMARY KEY,
    title VARCHAR(255) NOT NULL,
    description TEXT,
    is_completed BOOLEAN DEFAULT FALSE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);
```

## 📝 Author

- **Joe** - [yuliantoyu](https://github.com/yuliantoyu)

## 📄 License

This project is open source and available under the [MIT License](LICENSE).
