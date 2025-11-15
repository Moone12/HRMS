export default {
    path:"/kaoqin",
    name: "KaoQinManager",
    component: () => import("@/views/layout"),
    children: [{
        path: "",
        name: "KaoQinManagerChild",
        component: () => import("@/views/kaoqin"),
        meta: {
            title: "考勤管理",
            icon:"excel"
        }
    }]
}