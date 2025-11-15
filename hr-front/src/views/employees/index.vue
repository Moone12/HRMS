<template>
  <div class="dashboard-container">
    <div class="app-container">
      <PageTools :showBefore="true">
        <template #before>共{{ totalCount }}条记录</template>
        <!--注意插槽在vue3中的应用--->
        <template #after>
          <el-button
            size="small"
            type="primary"
            @click="showAddDialog = true"
            v-if="checkPermissionPoints('UserAdd')"
            >新增员工</el-button
          >
        </template>
      </PageTools>
      <!-- 放置表格和分页 -->
      <el-card>
        <el-table border :data="list">
          <el-table-column
            label="序号"
            prop="id"
          /><!--sortable表示可以进行排序--->
          <el-table-column label="姓名" prop="userName" />
          <el-table-column label="手机号" prop="userPhone" />
          <el-table-column label="部门" prop="departmentName" />
          <el-table-column
            label="入职时间"
            prop="createDate"
            :formatter="formatterValue"
          />
          <el-table-column label="操作" fixed="right" width="280">
            <template #default="scope">
              <el-button link size="small" @click="showSetRole(scope.row)"
                >分配角色</el-button
              >
              <el-button link size="small">查看</el-button>
              <el-button link size="small">转正</el-button>
              <el-button link size="small">调岗</el-button>
              <el-button link size="small">离职</el-button>
              <el-button link size="small">编辑</el-button>
              <el-button link size="small">删除</el-button>
            </template>
          </el-table-column>
        </el-table>
        <!-- 分页组件 -->
        <el-row
          type="flex"
          justify="center"
          align="middle"
          style="height: 60px"
        >
          <el-pagination
            layout="prev, pager, next"
            :total="totalCount"
            :page-size="pageSize"
            v-model:current-page="pageIndex"
            @current-change="handleCurrentPage"
          />
        </el-row>
      </el-card>
      <addEmployee
        :showAddDialog="showAddDialog"
        @closeDaialogEvent="closeDailog"
        @reloadDataEvent="loadEmployees"
      ></addEmployee>
      <!--弹出分配角色的窗口-->
      <el-dialog v-model="showRoleDialog" title="为用户分配角色">
        <!-- el-checkbox-group中的v-model绑定的数组，有两个作用：
         第一：如果所绑定的数组（checkRoleIdList）中有值，会 将该数组中的值取出来与复选框中的value属性值进行比对
         如果一致，则将对应的复选框选中.
         第二：将复选框选中，则会将选中的复选框的value属性的值，自动填充到数组（checkRoleIdList）
        -->
        <el-checkbox-group v-model="checkRoleIdList">
          <el-checkbox
            v-for="item in allRoles"
            :key="item.id"
            :label="item.roleName"
            :value="item.id"
          />
        </el-checkbox-group>

        <!-- ----------------确定取消按钮 -->
        <el-row type="flex" justify="center">
          <el-col :span="6">
            <el-button type="primary" size="small" @click="btnRoleOk"
              >确定</el-button
            >
            <el-button size="small" @click="showRoleDialog = false"
              >取消</el-button
            >
          </el-col>
        </el-row>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import { getEmployees, getUserRoleIds, setUserRole } from "@/api/user";
import { onMounted, reactive, ref, toRefs } from "vue";
import addEmployee from "./components/addEmployee.vue";
import { ElMessage } from "element-plus";
import { checkPermissionPoints } from "@/utils/index";
export default {
  name: "EmployeesComp",
  components: {
    addEmployee,
  },
  setup() {
    const pages = reactive({
      pageIndex: 1,
      pageSize: 2,
    });
    const list = ref([]); // 存储用户信息
    const showAddDialog = ref(false); // 控制添加员工窗口的显示与隐藏
    const totalCount = ref(0);
    const showRoleDialog = ref(false); // 控制角色分配窗口的显示与隐藏。
    const allRoles = ref([]); // 存储所有角色
    const checkRoleIdList = ref([]); // 存储员工以前具有的角色编号
    let userId = 0; // 分配角色的用户编号
    onMounted(async () => {
      await loadEmployees();
    });
    // 设置日期列格式
    const formatterValue = (row, column, cellValue, index) => {
      console.log("cellValue==", cellValue);
      const d = new Date(cellValue);
      return d.getFullYear() + "-" + (d.getMonth() + 1) + "-" + d.getDate();
    };
    const loadEmployees = async () => {
      const { rows, total } = await getEmployees(pages);
      list.value = rows;
      totalCount.value = total;
    };
    // 根据页码值，获取对应的数据
    const handleCurrentPage = async (pageIndex) => {
      console.log("pageIndex=", pageIndex);
      //  pages.pageIndex = pageIndex;
      await loadEmployees();
    };
    // 关闭窗口
    const closeDailog = () => {
      showAddDialog.value = false;
    };
    // 展示分配角色的窗口
    const showSetRole = async (row) => {
      // 发送请求，获取所有的角色，以及当前员工以前具有的角色编号
      const { roles, roleIds } = await getUserRoleIds(row.id);
      userId = row.id;
      console.log("roles==", roles);
      console.log("roleIds==", roleIds[0]);
      allRoles.value = roles;
      checkRoleIdList.value = roleIds[0];
      showRoleDialog.value = true;
    };
    // 完成角色分配
    const btnRoleOk = async () => {
      // 获取选中的角色的编号，以及员工的编号
      const roleIds =
        checkRoleIdList.value.length > 0
          ? checkRoleIdList.value.join(",")
          : "0"; // 1,2,3
      // 发送请求。
      try {
        await setUserRole(userId, roleIds);
        ElMessage({
          type: "success",
          message: "分配角色成功",
        });
      } catch (error) {
        console.log(error.message);
      }
    };
    return {
      list,
      totalCount,
      formatterValue,
      ...toRefs(pages),
      handleCurrentPage,
      showAddDialog,
      closeDailog,
      loadEmployees,
      showRoleDialog,
      showSetRole,
      allRoles,
      checkRoleIdList,
      btnRoleOk,
      checkPermissionPoints,
    };
  },
};
</script>

<style></style>
