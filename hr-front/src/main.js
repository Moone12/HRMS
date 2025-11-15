import { createApp } from 'vue'
import App from './App.vue'
import router from './router'
import store from './store'
import "@/utils/permissionAuthorz"
import "@/icons";
import UI from "@/components/index";
import * as ElementPlusIconsVue from '@element-plus/icons-vue'
const app = createApp(App);
for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
  app.component(key, component)
}
app.use(store).use(router).use(UI).mount('#app')
