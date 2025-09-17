import './assets/main.scss'

import { createApp } from 'vue'
import { createPinia } from 'pinia'
import piniaPluginPersistedstate from 'pinia-plugin-persistedstate';

import App from './App.vue'
import router from './router'

import ElementPlus from 'element-plus'
//import 'element-plus/theme-chalk/index.css'
//import 'element-plus/dist/index.css'
//import 'element-plus/theme-chalk/dark/css-vars.css'

const app = createApp(App)

//注册pinia 并使用持久化插件
const pinia = createPinia();
pinia.use(piniaPluginPersistedstate);
app.use(pinia)

app.use(router)
app.use(ElementPlus);

app.mount('#app')
