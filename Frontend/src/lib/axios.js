import axios from "axios";

export let api

const config = {
  baseURL: "https://localhost:7000/api/"
}
if (localStorage.getItem('jwt')) {
  const jwt = localStorage.getItem('jwt')
  config.headers = {
    'Authorization': `Bearer ${jwt}`
  }
}
api = axios.create(config)

export function setNewJWT(newJWT) {
  const newConfig = {
    baseURL: "https://localhost:7000/api/",
    headers: {
      'Authorization': `Bearer ${newJWT}`
    }
  }

  api = axios.create(newConfig)
}
