<template>
  <div class="api-test">
    <div class="card">
      <h1>🔌 API Connection Test</h1>
      <p class="lead">Test connection to backend services</p>

      <div class="test-buttons">
        <button @click="testWeather" class="btn">Test Weather API</button>
        <button @click="testDatabase" class="btn btn-secondary">Test Database</button>
        <button @click="testAll" class="btn btn-success">Test All</button>
      </div>

      <div v-if="loading" class="loading">
        <div class="spinner"></div>
        <p>Testing connection...</p>
      </div>

      <div v-if="results.length > 0" class="results">
        <h2>Results</h2>
        <div v-for="(result, index) in results" :key="index" class="result-item" :class="result.status">
          <div class="result-header">
            <span class="status-icon">{{ result.status === 'success' ? '✅' : '❌' }}</span>
            <span class="result-title">{{ result.name }}</span>
          </div>
          <div class="result-data">
            <pre>{{ JSON.stringify(result.data, null, 2) }}</pre>
          </div>
          <div class="result-time">
            Response time: {{ result.time }}ms
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import axios from 'axios'

export default {
  name: 'ApiTest',
  data() {
    return {
      loading: false,
      results: [],
      apiBaseUrl: 'http://43.156.187.121:5000'
    }
  },
  methods: {
    async testWeather() {
      this.loading = true
      const start = Date.now()
      try {
        const response = await axios.get(`${this.apiBaseUrl}/api/weather`)
        this.results.unshift({
          name: 'Weather API',
          status: 'success',
          data: response.data,
          time: Date.now() - start
        })
      } catch (error) {
        this.results.unshift({
          name: 'Weather API',
          status: 'error',
          data: { error: error.message },
          time: Date.now() - start
        })
      }
      this.loading = false
    },
    async testDatabase() {
      this.loading = true
      const start = Date.now()
      try {
        const response = await axios.get(`${this.apiBaseUrl}/api/weather/db-test`)
        this.results.unshift({
          name: 'Database Connection',
          status: 'success',
          data: response.data,
          time: Date.now() - start
        })
      } catch (error) {
        this.results.unshift({
          name: 'Database Connection',
          status: 'error',
          data: { error: error.message },
          time: Date.now() - start
        })
      }
      this.loading = false
    },
    async testAll() {
      this.results = []
      await this.testWeather()
      await this.testDatabase()
    }
  }
}
</script>

<style scoped>
.api-test h1 {
  margin-bottom: 0.5rem;
}

.lead {
  color: #666;
  margin-bottom: 2rem;
}

.test-buttons {
  display: flex;
  gap: 1rem;
  flex-wrap: wrap;
  margin-bottom: 2rem;
}

.btn-secondary {
  background: linear-gradient(135deg, #11998e 0%, #38ef7d 100%);
}

.btn-success {
  background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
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

.results {
  margin-top: 2rem;
}

.results h2 {
  margin-bottom: 1rem;
}

.result-item {
  background: #f8f9fa;
  border-radius: 8px;
  padding: 1rem;
  margin-bottom: 1rem;
  border-left: 4px solid #ccc;
}

.result-item.success {
  border-left-color: #28a745;
}

.result-item.error {
  border-left-color: #dc3545;
}

.result-header {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  margin-bottom: 0.5rem;
}

.status-icon {
  font-size: 1.2rem;
}

.result-title {
  font-weight: 600;
}

.result-data {
  background: #fff;
  padding: 1rem;
  border-radius: 5px;
  margin: 0.5rem 0;
}

.result-data pre {
  margin: 0;
  font-size: 0.85rem;
  overflow-x: auto;
}

.result-time {
  font-size: 0.85rem;
  color: #666;
}
</style>
