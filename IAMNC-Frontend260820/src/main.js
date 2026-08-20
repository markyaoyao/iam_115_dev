import { createApp } from 'vue';
import { createPinia } from 'pinia';
import { createBootstrap } from 'bootstrap-vue-next';

import App from './App.vue';
import router from './router/index.js';

import 'bootstrap/dist/css/bootstrap.css';
import 'bootstrap-vue-next/dist/bootstrap-vue-next.css';
import './helpers/clock-timepicker';
import './helpers/bootstrap-datepicker/bootstrap-datepicker.js';
import './helpers/bootstrap-datepicker/bootstrap-datepicker3.css';

import 'bootstrap-icons/font/bootstrap-icons.css';
import './assets/styles/base.scss';
import 'bootstrap/dist/js/bootstrap.bundle.min.js';

// Globally register project custom components (V1 + common)
import GlobalComponents from '@/plugins/global-components';

// 創建應用實例
const app = createApp(App);
const bootstrap = createBootstrap();
app.use(bootstrap);
app.use(GlobalComponents);
app.use(createPinia());
app.use(router);

// 掛載應用
app.mount('#app');
