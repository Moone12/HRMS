import request from "@/utils/request"
// 请求登录接口
export function login(data) {
    return request({
        method: "post",
        url: "api/login",
        data
    })
}
// 获取登录成功的用户信息
export function getUserInfo(mobile) {
    return request({
        method: "get",
        url: "api/users?mobile=" + mobile,
       
    })
}
// 获取员工部分信息
export function getSimpleUser() {
    return request({
        method: "get",
        url:"api/users/simples"
    })
}
// 获取员工的信息
export function getEmployees(params) {
    return request({
        method: "get",
        url: "api/users/pages",
        params
    })
}
// 添加员工
export function createEmployess(data) {
    return request({
        method: "post",
        url: "api/users",
        data
    })
}
// 获取角色信息以及某个员工以前具有的角色编号
export function getUserRoleIds(userId) {
    return request({
        method: "get",
        url:`api/users/${userId}/roles` 
    })
}
// 完成员工角色的分配.
export function setUserRole(userId,data) {
    return request({
        method: "post",
        url:`api/users/${userId}/roles/${data}`
    })
}


