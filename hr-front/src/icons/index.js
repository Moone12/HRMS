// 下面三行代码的任务是 把 同级目录的 svg目录下的.svg图片引入到项目中来
// 第一个参数表示要查找的目录地址
// 第二个参数：表示是否查找子目录
// 第三个参数：正则表达式，匹配对应的文件
const req = require.context("./svg", false, /\.svg$/);
const requireAll = (requireContext) => {
  const result = requireContext.keys().map(requireContext);
  return result;
};

requireAll(req);

// 相当于把svg下的所有的svg图片打包到了项目中
// 如果想用svg图片 就在svg目录下去寻找就可以了