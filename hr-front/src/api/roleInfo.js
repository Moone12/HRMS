import request from "@/utils/request"
// 获取角色信息
export function getAllRoles(params) {
    return request({
        method: "get",
        url: "api/roles",
        params
    })
}
// 获取某个角色以前具有的权限编号
export function getRolePermissions(roleId) {
    return request({
        method: "get",
        url:`api/roles/${roleId}/permissions`
    })
}
// 给某个角色分配权限
export function setRolePermissionInfo(roleId, perIds) {
    return request({
        method: "post",
        url:`api/roles/${roleId}/permissions/${perIds}`
    })
}