export default {
    path: "/departments",
    name: "DepartmentManager",
    component: () => import("@/views/layout"),
    children: [{
        path: "",
        name: "deparmentChild",
        component: () => import("@/views/departments"),
        meta: {
            title: "部门管理",
            icon:"table"
        }
    }]
}