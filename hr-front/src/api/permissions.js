import request from "@/utils/request"
// 获取权限列表
export function getPermissions(params) {
    return request({
        method: "get",
        url: "api/permissions",
        params
    })
}
// 添加权限
export function addPermissons(data) {
    return request({
        method: "post",
        url: "api/permissions",
        data
    })
}
// 获取所有的权限信息
export function getAllPermissions() {
    return request({
        method: "get",
        url:"api/permissions/pers"
    })
}