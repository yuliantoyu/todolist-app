<template>
  <div class="todolist">
    <div class="card">
      <h1>📝 TodoList</h1>
      <p class="subtitle">Manage your tasks efficiently</p>

      <!-- Add Todo Form -->
      <div class="add-todo">
        <input 
          v-model="newTodo.title" 
          @keyup.enter="addTodo"
          placeholder="What needs to be done?"
          class="todo-input"
        />
        <textarea 
          v-model="newTodo.description" 
          placeholder="Description (optional)"
          class="todo-textarea"
        ></textarea>
        <button @click="addTodo" class="btn btn-add">Add Task</button>
      </div>

      <!-- Loading State -->
      <div v-if="loading" class="loading">
        <div class="spinner"></div>
        <p>Loading tasks...</p>
      </div>

      <!-- Empty State -->
      <div v-else-if="todos.length === 0" class="empty-state">
        <span class="empty-icon">🎉</span>
        <p>No tasks yet! Add one above.</p>
      </div>

      <!-- Todo List -->
      <div v-else class="todo-list">
        <div 
          v-for="todo in todos" 
          :key="todo.id" 
          class="todo-item"
          :class="{ completed: todo.isCompleted }"
        >
          <div class="todo-checkbox" @click="toggleTodo(todo.id)">
            <span v-if="todo.isCompleted">✅</span>
          </div>
          <div class="todo-content">
            <h3>{{ todo.title }}</h3>
            <p v-if="todo.description">{{ todo.description }}</p>
          </div>
          <div class="todo-actions">
            <button @click="deleteTodo(todo.id)" class="btn-delete">🗑️</button>
          </div>
        </div>
      </div>

      <!-- Stats -->
      <div v-if="todos.length > 0" class="stats">
        <span>Total: {{ todos.length }}</span>
        <span>Completed: {{ todos.filter(t => t.isCompleted).length }}</span>
        <span>Pending: {{ todos.filter(t => !t.isCompleted).length }}</span>
      </div>
    </div>
  </div>
</template>

<script>
import axios from 'axios'

export default {
  name: 'TodoList',
  data() {
    return {
      todos: [],
      newTodo: {
        title: '',
        description: ''
      },
      loading: false,
      apiBaseUrl: 'http://43.156.187.121:5001'
    }
  },
  mounted() {
    this.fetchTodos()
  },
  methods: {
    async fetchTodos() {
      this.loading = true
      try {
        const response = await axios.get(`${this.apiBaseUrl}/api/todos`)
        this.todos = response.data
      } catch (error) {
        console.error('Error fetching todos:', error)
        alert('Failed to load todos')
      } finally {
        this.loading = false
      }
    },
    async addTodo() {
      if (!this.newTodo.title.trim()) return

      try {
        await axios.post(`${this.apiBaseUrl}/api/todos`, this.newTodo)
        this.newTodo = { title: '', description: '' }
        await this.fetchTodos()
      } catch (error) {
        console.error('Error adding todo:', error)
        alert('Failed to add todo')
      }
    },
    async toggleTodo(id) {
      try {
        await axios.patch(`${this.apiBaseUrl}/api/todos/${id}/toggle`)
        await this.fetchTodos()
      } catch (error) {
        console.error('Error toggling todo:', error)
        alert('Failed to update todo')
      }
    },
    async deleteTodo(id) {
      if (!confirm('Are you sure you want to delete this task?')) return

      try {
        await axios.delete(`${this.apiBaseUrl}/api/todos/${id}`)
        await this.fetchTodos()
      } catch (error) {
        console.error('Error deleting todo:', error)
        alert('Failed to delete todo')
      }
    }
  }
}
</script>

<style scoped>
.todolist {
  animation: fadeIn 0.5s ease;
}

@keyframes fadeIn {
  from { opacity: 0; transform: translateY(20px); }
  to { opacity: 1; transform: translateY(0); }
}

h1 {
  font-size: 2rem;
  margin-bottom: 0.5rem;
}

.subtitle {
  color: #666;
  margin-bottom: 2rem;
}

.add-todo {
  margin-bottom: 2rem;
  padding: 1.5rem;
  background: #f8f9fa;
  border-radius: 10px;
}

.todo-input {
  width: 100%;
  padding: 0.75rem;
  border: 2px solid #e0e0e0;
  border-radius: 5px;
  font-size: 1rem;
  margin-bottom: 0.5rem;
  transition: border-color 0.3s;
}

.todo-input:focus {
  outline: none;
  border-color: #667eea;
}

.todo-textarea {
  width: 100%;
  padding: 0.75rem;
  border: 2px solid #e0e0e0;
  border-radius: 5px;
  font-size: 0.9rem;
  min-height: 60px;
  resize: vertical;
  font-family: inherit;
}

.todo-textarea:focus {
  outline: none;
  border-color: #667eea;
}

.btn-add {
  width: 100%;
  margin-top: 0.5rem;
}

.loading {
  text-align: center;
  padding: 2rem;
}

.spinner {
  width: 40px;
  height: 40px;
  border: 4px solid #f3f3f3;
  border-top: 4px solid #667eea;
  border-radius: 50%;
  margin: 0 auto 1rem;
  animation: spin 1s linear infinite;
}

@keyframes spin {
  0% { transform: rotate(0deg); }
  100% { transform: rotate(360deg); }
}

.empty-state {
  text-align: center;
  padding: 3rem;
  color: #666;
}

.empty-icon {
  font-size: 4rem;
  display: block;
  margin-bottom: 1rem;
}

.todo-list {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.todo-item {
  display: flex;
  align-items: center;
  padding: 1rem;
  background: #f8f9fa;
  border-radius: 8px;
  border-left: 4px solid #667eea;
  transition: all 0.3s;
}

.todo-item:hover {
  background: #f0f0f0;
}

.todo-item.completed {
  border-left-color: #28a745;
  opacity: 0.7;
}

.todo-item.completed .todo-content h3 {
  text-decoration: line-through;
  color: #666;
}

.todo-checkbox {
  width: 30px;
  height: 30px;
  border: 2px solid #667eea;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  margin-right: 1rem;
  font-size: 1rem;
  transition: all 0.3s;
}

.todo-item.completed .todo-checkbox {
  background: #28a745;
  border-color: #28a745;
  color: white;
}

.todo-content {
  flex: 1;
}

.todo-content h3 {
  margin: 0;
  font-size: 1rem;
  color: #333;
}

.todo-content p {
  margin: 0.25rem 0 0;
  font-size: 0.85rem;
  color: #666;
}

.todo-actions {
  margin-left: 1rem;
}

.btn-delete {
  background: transparent;
  border: none;
  font-size: 1.2rem;
  cursor: pointer;
  padding: 0.5rem;
  transition: transform 0.2s;
}

.btn-delete:hover {
  transform: scale(1.2);
}

.stats {
  display: flex;
  justify-content: space-around;
  padding: 1rem;
  margin-top: 1rem;
  background: #f0f0f0;
  border-radius: 8px;
  font-size: 0.9rem;
  color: #666;
}

.stats span {
  padding: 0.5rem 1rem;
}
</style>
