import { getTokenInfo, setTokenInfo,removeTokenInfo } from "@/utils/strorage"
import { login, getUserInfo } from "@/api/user";
import {resetRouter} from "@/router/index"
export default {
    namespaced:true,
    state() {
        return {
            token: getTokenInfo(), // 登录成功的用户的token
            userInfo: {}, // 表示登录成功的用户信息
            permissionPoints:[]
        }
    },
    mutations: {
        // 将服务端登录接口返回的token字符串，存储到vuex中的state中的token属性中.
        // 同时，也要在localStorage存储一份。
        setToken(state,playload) {
            state.token = playload;
            setTokenInfo(playload);
        },
        // 退出系统，要删除token信息
        removeToken(state) {
            state.token = null;
            removeTokenInfo();
        },
        // 保存用户信息
        setUserInfo(state, playload) {
            const { user, permissoins } = playload;
            state.userInfo = user;
            // permissoins:存储的是当前登录员工具有的权限编码信息(功能权限校验使用)。
            state.permissionPoints = permissoins.points;
        },
        // 退出系统，清空用户信息
        removeUserInfo(state) {
            state.userInfo = {};
            state.permissionPoints = [];
        }
    },
    actions: {
        // 发送登录请求
        // payload:存储的是登录表单中用户输入的手机号与密码（js 对象）
       async userLoginAsync(context, playload) {
            const result = await login(playload);// result.data.success
           // if (result.data.success) {
                context.commit("setToken",result);
          //  }   
        },
        // 获取登录成功的用户信息
        async getLoginUserInfo(context) {
            const userPhone = localStorage.getItem("userPhone");
            if (userPhone !== null) {
                const result = await getUserInfo(userPhone);
                context.commit("setUserInfo", result);
                return result;
            }
          
        },
        // 用户退出系统
        userLogOut(context) {
            context.commit("removeToken");
            context.commit("removeUserInfo");
            localStorage.removeItem("userPhone");
            resetRouter();// 重置路由。
            // 调用permission模块中的mutations选项中的setRoutes方法
            // 需要添加第三个参数，该参数是一个对象，root属性取值true,表示返回到根模块（index.js）
            // 返回到了store仓库。
            context.commit("permission/setRoutes", [],{root:true});
        }
    }
}