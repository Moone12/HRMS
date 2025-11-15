import router from "@/router"
import store from "@/store"
import NProgress from "nprogress"; // --------------------引入一份进度条插件
import "nprogress/nprogress.css"; // ------------------------引入进度条样式
const whiteList = ["/login", "/404"];
router.beforeEach(async(to, from,next) => {
    if (store.state.user.token !== null) {
        NProgress.start();// 开启进度条
        // 表示用户登录了
        if (to.path === "/login") {
            next("/");
        } else {
            if (!store.state.user.userInfo.id) {// {}.id  null.id
                const { permissoins } = await store.dispatch("user/getLoginUserInfo");
                // 根据获取到的菜单权限编码，对动态的路由规则对象进行过滤。
                const routes = await store.dispatch("permission/filterRouter", permissoins.menus);
                console.log("routes==",routes);
                // 把过来出来的动态路由规则对象，添加到路由对象router中。
                routes.forEach(item => {
                    router.addRoute(item);
                })
                // 给router路由对象添加404的路由规则
                router.addRoute({
                path: "/:pathMatch(.*)*", // 没有其他的路由规则相匹配
                component: () => import("@/views/404.vue"),
                })
                next(to.path);
            } else {
                next();   
            }
          
        }
    } else {
        // 表示用户没有登录。
        // indexOf:查找某个元素是否在数组中，如果存在，返回该元素的下标
        // 如果不存在，返回-1.
        if (whiteList.indexOf(to.path)>-1) {
            next();// 继续访问.
        } else {
            next("/login");
       }
    }
})
router.afterEach(() => {
    NProgress.done(); // -----------------------------关闭进度条
})