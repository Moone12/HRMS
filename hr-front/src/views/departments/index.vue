<template>
  <div class="dashboard-container">
    <div class="app-container">
      <el-card>
        <treeTools
          :treeNode="company"
          :isRoot="false"
          @addDepartEvent="showAddDialog"
        ></treeTools>
        <el-tree :data="departs" :props="defaultProps" default-expand-all>
          <template #default="{ node, data }">
            <treeTools
              :treeNode="data"
              @deleteDepartEvent="loadDepartments"
              @addDepartEvent="showAddDialog"
              @editDepartEvent="showEditDialog"
            ></treeTools>
          </template>
        </el-tree>
      </el-card>
    </div>
  </div>
  <addDepart
    :dialogVisible="showAddDialogVisiable"
    @closeAddDaialogEvent="handleCloseDialog"
    :treeNode="node"
    @deparmentCompletedEvent="loadDepartments"
    ref="addDepartRef"
  ></addDepart>
</template>
<script>
import { reactive, onMounted, ref } from "vue";
import treeTools from "./components/treeTools.vue";
import { getDeparments } from "@/api/department";
import { tranListToTreeData } from "@/utils";
import addDepart from "./components/addDepart.vue";
export default {
  name: "DepartmentComp",
  components: {
    treeTools,
    addDepart,
  },
  setup() {
    const company = reactive({
      departmentName: "XXX公司",
      manager: "负责人",
      id: 0,
    });
    // 存储部门信息
    const departs = reactive([]);
    const addDepartRef = ref(); // 获取addDepart子组件的实例
    const node = ref(); // 存储的是所单击添加菜单对应的部门信息
    const showAddDialogVisiable = ref(false); // 控制添加部门窗口的显示与隐藏
    onMounted(async () => {
      await loadDepartments();
    });
    // 发送请求，获取所有部门信息
    const loadDepartments = async () => {
      const result = await getDeparments(); // 发送请求，获取所有部门信息
      // 在根部门中添加chilren属性，并且chilren属性中保存了所有的子部门
      departs.length = 0;
      departs.push(...tranListToTreeData(result, 0));
    };
    // 展示添加部门的窗口
    const showAddDialog = (departNode) => {
      node.value = departNode; // 存储了，所单击的添加部门菜单对应的部门信息
      // console.log("departNode=", departNode);
      showAddDialogVisiable.value = true; // 展示添加部门的窗口
    };
    // 展示编辑部门的窗口
    const showEditDialog = (departNode) => {
      node.value = departNode;
      // 发送请求，获取要编辑的部门信息。
      addDepartRef.value.loadEditDepartment(node.value.id);
      showAddDialogVisiable.value = true; // 弹出了编辑窗口。
    };

    // 关闭窗口
    const handleCloseDialog = () => {
      showAddDialogVisiable.value = false;
    };

    const defaultProps = {
      children: "children",
      label: "departmentName",
    };
    return {
      departs,
      defaultProps,
      company,
      loadDepartments,
      showAddDialog,
      showAddDialogVisiable,
      handleCloseDialog,
      node,
      showEditDialog,
      addDepartRef,
    };
  },
};
</script>
