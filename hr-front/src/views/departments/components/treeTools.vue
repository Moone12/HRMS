<template>
  <!--解构出传递给作用域插槽中的数据，data是每个节点的数据对象--->
  <el-row style="height: 40px; width: 100%" align="middle"
    ><!--这里展示的结构与头部类似，所以将头部中使用的el-row直接拷贝到当前的树形组件中，然后进行调整。同时这里设置了el-row的高度与宽度 以及垂直居中--->
    <el-col :span="20">
      <span>{{ treeNode.departmentName }}</span>
    </el-col>
    <el-col :span="4">
      <el-row justify="end">
        <el-col :span="12">{{ treeNode.manager }}</el-col>
        <el-col :span="12">
          <el-dropdown @command="handleCommand">
            <span class="el-dropdown-link">
              操作
              <el-icon class="el-icon--right">
                <ArrowDown />
              </el-icon>
            </span>
            <!-- 下拉菜单 -->
            <template #dropdown>
              <el-dropdown-menu>
                <el-dropdown-item command="add">添加子部门</el-dropdown-item>
                <el-dropdown-item command="edit" v-if="isRoot"
                  >编辑部门</el-dropdown-item
                >
                <el-dropdown-item command="delete" v-if="isRoot"
                  >删除部门</el-dropdown-item
                >
              </el-dropdown-menu>
            </template>
          </el-dropdown>
        </el-col>
      </el-row>
    </el-col>
  </el-row>
</template>
<script>
import { deleteDeparment } from "@/api/department";
export default {
  name: "TreeTools",
  props: {
    treeNode: {
      type: Object,
      required: true,
    },
    isRoot: {
      type: Boolean,
      default: true,
    },
  },
  setup(props, { emit }) {
    const handleCommand = (command) => {
      if (command === "add") {
        // 添加（ props.treeNode:表示所单击的部门信息）
        emit("addDepartEvent", props.treeNode);
      } else if (command === "edit") {
        // 编辑
        emit("editDepartEvent", props.treeNode);
      } else {
        // 删除（获取要删除的部门编号）
        ElMessageBox.confirm(
          `你确定要删除 ${props.treeNode.departmentName} 部门吗?`,
          "删除部门",
          {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning",
          }
        )
          .then(async () => {
            await deleteDeparment(props.treeNode.id);
            emit("deleteDepartEvent"); // 删除成功以后，触发事件，目的，重新加载tree组件的部门数据。
            ElMessage({
              type: "success",
              message: "删除成功",
            });
          })
          .catch(() => {
            ElMessage({
              type: "info",
              message: "取消删除",
            });
          });
      }
    };

    return {
      handleCommand,
    };
  },
};
</script>
