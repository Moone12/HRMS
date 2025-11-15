import { staticRoutes,asyncRoutes } from "@/router/index"
export default {
    namespaced: true,
    state() {
        return {
            // routes:存储了所有的静态路由规则对象，还有根据登录员工获取到的菜单权限编码过滤出来的动态路由规则对象
            // routes默认值是静态路由规则对象
            routes:staticRoutes
        }
    },
    mutations: {
        // 更新state中的routes
        // newRoutes:根据菜单权限编码过滤出来的动态路由规则对象
        setRoutes(state, newRoutes) {
            //state.routes = newRoutes;// 错误：原因是：会将routes中存储的静态路由规则对象给覆盖了
            state.routes = [...staticRoutes, ...newRoutes];
        }
    },
    actions: {
        // 根据传递过来的菜单权限编码，查找对应的动态路由规则对象。
        filterRouter(context, menus) {
            const routes = [];// 存储了根据菜单权限编码过滤出来的所有的动态路由规则对象
            menus.forEach(item => {
               routes.push(...asyncRoutes.filter(route => route.name === item));
            })
            context.commit("setRoutes", routes);
            return routes;
        }
    }
}