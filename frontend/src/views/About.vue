<template>
  <div class="about">
    <div class="card">
      <h1>About This Project</h1>
      <p class="lead">Full Stack Development Environment</p>

      <div class="tech-stack">
        <h2>🛠️ Tech Stack</h2>
        <ul>
          <li><strong>Frontend:</strong> Vue 3 + Vite</li>
          <li><strong>Backend:</strong> PHP 7.4, PHP 8.4, .NET 8 API</li>
          <li><strong>Database:</strong> MySQL 8.0</li>
          <li><strong>Containerization:</strong> Docker</li>
        </ul>
      </div>

      <div class="endpoints">
        <h2>🔌 Available Endpoints</h2>
        <table>
          <thead>
            <tr>
              <th>Service</th>
              <th>URL</th>
              <th>Port</th>
            </tr>
          </thead>
          <tbody>
            <tr>
              <td>PHP 7.4</td>
              <td>http://43.156.187.121:8074</td>
              <td>8074</td>
            </tr>
            <tr>
              <td>PHP 8.4</td>
              <td>http://43.156.187.121:8084</td>
              <td>8084</td>
            </tr>
            <tr>
              <td>.NET 8 API</td>
              <td>http://43.156.187.121:5000</td>
              <td>5000</td>
            </tr>
            <tr>
              <td>MySQL</td>
              <td>43.156.187.121</td>
              <td>3306</td>
            </tr>
            <tr>
              <td>Vue Dev</td>
              <td>http://43.156.187.121:5173</td>
              <td>5173</td>
            </tr>
            <tr>
              <td>Vue Prod</td>
              <td>http://43.156.187.121:8081</td>
              <td>8081</td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'About'
}
</script>

<style scoped>
.about h1 {
  color: #333;
  margin-bottom: 0.5rem;
}

.lead {
  color: #666;
  font-size: 1.2rem;
  margin-bottom: 2rem;
}

.tech-stack, .endpoints {
  margin: 2rem 0;
}

.tech-stack h2, .endpoints h2 {
  margin-bottom: 1rem;
  color: #333;
}

ul {
  list-style: none;
  padding: 0;
}

li {
  padding: 0.5rem 0;
  border-bottom: 1px solid #eee;
}

table {
  width: 100%;
  border-collapse: collapse;
}

th, td {
  padding: 0.75rem;
  text-align: left;
  border-bottom: 1px solid #eee;
}

th {
  background: #f8f9fa;
  font-weight: 600;
}
</style>
