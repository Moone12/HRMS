const port = process.env.port
const AutoImport = require('unplugin-auto-import/webpack')
const Components = require('unplugin-vue-components/webpack')
const { ElementPlusResolver } = require('unplugin-vue-components/resolvers')
const { defineConfig } = require('@vue/cli-service')
const path =require("path");
function resolve(dir){
  // __dirname：获取绝对路径
  
  return path.join(__dirname,dir)
}
module.exports = defineConfig({
  transpileDependencies: true,
  lintOnSave: false,
  chainWebpack: (config) => {
    config.plugin("html").tap((args) => {
     console.log("args===", args);
        // // args相当于 html模板中 htmlWebpackplugin.options
      args[0].title = "人力资源管理平台"; // 这里修改了网站的标题
      return args;
    });

     // 第二项配置
    config.module.rule("svg").exclude.add(resolve("src/icons")).end();
    config.module
      .rule("icons")
      .test(/\.svg$/)
      .include.add(resolve("src/icons"))
      .end()
      .use("svg-sprite-loader")
      .loader("svg-sprite-loader")
      .options({
        symbolId: "icon-[name]",  // 注意这里添加了`icon`前缀，所以在定义图标组件的时候  <use :xlink:href="'#icon-' + `${iconClass}`" />这里也添加了icon前缀，注意#不能省略。
      })
      .end();
  },
  configureWebpack: {
    plugins: [
    AutoImport({
      resolvers: [ElementPlusResolver()],
    }),
    Components({
      resolvers: [ElementPlusResolver()],
    }),
  ],
  },
  devServer: {
    port
  }
})
