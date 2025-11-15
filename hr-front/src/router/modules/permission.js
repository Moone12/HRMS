export default {
    path:"/permissions",
    name: "PermissionManager",
    component: () => import("@/views/layout"),
    children: [
        {
            path: "",
            name: "permissionsChild",
            component: () => import("@/views/permission"),
            meta: {
                title: "权限管理",
                icon:"lock"
            }
        }
    ]
    
}