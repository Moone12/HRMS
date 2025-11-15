export default {
    path:"/salarys",
    name: "SalaryManager",
    component: () => import("@/views/layout"),
    children: [{
        path: "",
        name: "SalaryManagerChild",
        component: () => import("@/views/salarys"),
        meta: {
            title: "薪资管理",
            icon:"money"
        }
    }]
}