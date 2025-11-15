import store from "@/store";
//将数组中的数据转换成树形数据(使用递归算法)
export function tranListToTreeData(list, rootValue) {
    var arr = [];
    list.forEach((item) => {
        // parentId属性值为0，表示跟节点
      if (item.parentId === rootValue) {
        // 找到之后 就要去找 item 下面有没有子节点
        const children = tranListToTreeData(list, item.id);
        if (children.length) {
          // 如果children的长度大于0 说明找到了子节点
          item.children = children;
        }
        arr.push(item); // 将内容加入到数组中
      }
    });
    return arr;
}
  
// 校验功能权限
// key:表示传递过来的某个功能权限的编码
export function checkPermissionPoints(key) {
  const permissionPoints = store.state.user.permissionPoints;
  if (permissionPoints.length > 0) {
    return  permissionPoints.some(item => item === key);
  }
  return false;
}