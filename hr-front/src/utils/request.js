import store from "@/store";
import axios from "axios";
import router from "@/router";
import { ElMessage } from "element-plus";

const service = axios.create({
    baseURL: process.env.VUE_APP_BASE_API,
    timeout:5000 // 超时时间
});// 创建axios对象
// 请求拦截器(当通过axios对象向后端的api接口发送请求时，先执行请求拦截器)
// 请求拦截器可以对发送给后端接口的数据，做进一步的处理
service.interceptors.request.use((config) => { 
    // 判断vuex中是否有token
    if (store.state.user.token !== null) {
        // vuex中有token,给请求报文的请求头中添加Authorization，注意：该属性的内容格式
        config.headers["Authorization"] = `Bearer ${store.state.user.token}`;

    }
    // 注意：该语句作用：是让axios继续请求的发送
    return config;
  }, (error) => {
     return Promise.reject(error);// 抛出异常
});
// 响应拦截器(后端接口返回的的响应数据，先交给响应拦截，所以可以在响应拦截器中对接口返回的数据做进一步处理)
// 再将处理后的数据返回的axios中的then回调函数。
// use函数第一个参数是一个函数表示：如果服务端接口返回的响应数据没有问题，会调用该函数，并且把响应数据传递给改函数
// 第二个参数也是一个函数表示：服务端接口处理请求的时候，出现异常，会返回错误信息，返回的错误信息交给第二个函数。
service.interceptors.response.use((response) => {
    const { success, message, data } = response.data;
    if (success) {
        return data;// 把服务端接口返回的具体的返回到发请求的位置。
    } else {
        ElMessage.error(message);
        return Promise.reject(message);
    }

}, (error) => {
    if (error.response && error.response.headers["act"] && error.response.headers["act"] === "expired") {
        store.dispatch("user/userLogOut");// 退出登录
        router.push("/login");
    } else {
         ElMessage.error(error.message);
    }
   
    return Promise.reject(error);// 抛出异常
});

export default service;

