<template>
  <div class="home">
    <div class="card">
      <h1>🚀 Welcome to Vue.js Frontend</h1>
      <p class="subtitle">Development Environment</p>

      <div class="features">
        <div class="feature">
          <span class="icon">⚡</span>
          <h3>Vue 3 + Vite</h3>
          <p>Modern frontend stack with hot reload</p>
        </div>
        <div class="feature">
          <span class="icon">🛣️</span>
          <h3>Vue Router</h3>
          <p>Client-side routing</p>
        </div>
        <div class="feature">
          <span class="icon">🔌</span>
          <h3>API Ready</h3>
          <p>Connect to backend services</p>
        </div>
      </div>

      <div class="cta">
        <router-link to="/api" class="btn">Test API Connection</router-link>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'Home'
}
</script>

<style scoped>
.home {
  animation: fadeIn 0.5s ease;
}

@keyframes fadeIn {
  from { opacity: 0; transform: translateY(20px); }
  to { opacity: 1; transform: translateY(0); }
}

h1 {
  font-size: 2.5rem;
  margin-bottom: 0.5rem;
  color: #333;
}

.subtitle {
  color: #666;
  font-size: 1.2rem;
  margin-bottom: 2rem;
}

.features {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 1.5rem;
  margin: 2rem 0;
}

.feature {
  text-align: center;
  padding: 1.5rem;
  background: #f8f9fa;
  border-radius: 10px;
}

.icon {
  font-size: 3rem;
  display: block;
  margin-bottom: 0.5rem;
}

.feature h3 {
  margin-bottom: 0.5rem;
  color: #333;
}

.feature p {
  color: #666;
  font-size: 0.9rem;
}

.cta {
  text-align: center;
  margin-top: 2rem;
}

.btn {
  display: inline-block;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  text-decoration: none;
  padding: 1rem 2rem;
  border-radius: 5px;
  font-weight: bold;
  transition: transform 0.2s;
}

.btn:hover {
  transform: translateY(-2px);
}
</style>
