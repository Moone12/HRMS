import SvgIcon from "@/components/SvgIcon";
import PageTools from "@/components/PageTools"
export default {
    install(app) {
        // 公共组件注册
    app.component(SvgIcon.name, SvgIcon);
    app.component(PageTools.name, PageTools);
    
  },
};