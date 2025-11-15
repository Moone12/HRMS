
export default {
    path: "/employees",
    name: "UserManager",
    component: ()=>import("@/views/layout"),
    children: [
        {
            path: "",
            name: "employeesChild",
            component: () => import("@/views/employees"),
            meta: {
                title: "员工管理",
                icon:"peoples"
            }
        }
    ]
}