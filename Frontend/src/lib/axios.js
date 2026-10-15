import axios from "axios";

const config = {
  baseURL: "https://localhost:7094/api/"
}
if (localStorage.getItem('user')) {
  const user = JSON.parse(localStorage.getItem('user'))
  config.headers = {
    'Authorization': `Bearer ${user.token}`
  }
}

export const api = axios.create(config)
