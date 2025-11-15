import { createRouter, createWebHashHistory } from 'vue-router'
import EmployeeRouter from "@/router/modules/employee"
import DepartmentRouter from "@/router/modules/department"
import RoleInfoRouter from "@/router/modules/roleInfo"
import PermissionRouter from "@/router/modules/permission"
import SalaryRouter from "@/router/modules/salary"
import KaoQinRouter from "@/router/modules/kaoqin"
// 静态路由规则对象
export const staticRoutes = [
  {
    path: '/',
    name: 'layout',
    redirect:"dasboard",
    component: () => import("@/views/layout"),
    children: [{
      path: "dasboard",
      name: "dasboard",
      component: () => import("@/views/dasboard"),
      meta: {
        title: "首页",
        icon:"dashboard"
      }
      
    }]
  },
  {
    path: "/login",
    name: "login",
    hidden:true,
    component:()=>import("@/views/login")
  }
    
]
// 定义动态路由规则对象
export const asyncRoutes = [
  EmployeeRouter, 
  DepartmentRouter,
  RoleInfoRouter,
  PermissionRouter,
  SalaryRouter,
  KaoQinRouter
]

const router = createRouter({
  history: createWebHashHistory(),
  routes:[...staticRoutes]
})
// 重置路由
export function resetRouter(){
   const newRouter = createRouter({
     history: createWebHashHistory(),
    routes:[...staticRoutes]}
    );
    // matcher就是路由表的数据
    // 这里是将新路由的数据赋值给了整个原有router,也就是把路由数据还原成最初的状态。
    // 路由的最初状态只有静态路由。
    router.matcher = newRouter.matcher;
}

export default router
