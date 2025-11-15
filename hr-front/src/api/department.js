import request from "@/utils/request"
// 获取部门信息
export function getDeparments() {
    return request({
        method: "get",
        url:"api/deparments"
    })
}

// 删除某个部门
export function deleteDeparment(id) {
    return request({
        method: "delete",
        url:`api/deparments/${id}`
    })
}
// 新增部门
export function createDepartment(data) {
    return request({
        method: "post",
        url: "api/deparments",
        data
    })
}
// 获取某个部门的信息
export function getDepartmentById(id) {
    return request({
        method: "get",
        url:`api/deparments/${id}`
    })
}
// 更新某个部门信息
export function updateDeparment(data) {
    return request({
        method: "put",
        url: `api/deparments/${data.id}`,
        data
    })
}