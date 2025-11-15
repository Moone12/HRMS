export default {
    path: "/roleInfos",
    name: "RoleManager",
    component: () => import("@/views/layout"),
    children: [
        {
            path: "",
            name: "roleInfoChild",
            component: () => import("@/views/roleInfo"),
            meta: {
                title: "角色管理",
                icon:"link"
            }
        }
    ]
}