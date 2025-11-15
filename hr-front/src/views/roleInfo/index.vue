<template>
  <div class="dashboard-container">
    <div class="app-container">
      <el-card>
        <!-- 新增角色按钮 -->
        <el-row style="height: 60px">
          <el-button size="small" type="primary">新增角色</el-button>
        </el-row>
        <!-- 表格 -->
        <el-table :border="true" :data="list">
          <el-table-column label="序号" width="120" prop="id" />
          <el-table-column label="角色名称" width="240" prop="roleName" />
          <el-table-column label="描述" prop="remark" />
          <el-table-column label="操作">
            <template #default="scope">
              <el-button
                size="small"
                type="success"
                @click="showSetPermission(scope.row.id)"
                >分配权限</el-button
              >
              <el-button size="small" type="primary">编辑</el-button>
              <el-button size="small" type="danger">删除</el-button>
            </template>
          </el-table-column>
        </el-table>
        <!-- 分页组件 -->
        <el-row type="flex" justify="center" style="height: 60px">
          <!-- 分页组件 -->
          <el-pagination
            layout="prev, pager, next"
            :total="totalCount"
            :page-size="pageSize"
            v-model:current-page="pageIndex"
            @current-change="handleCurrentPage"
          />
        </el-row>
      </el-card>

      <!-- 给角色分配权限的窗口 -->
      <el-dialog
        title="分配权限"
        v-model="showPermDialog"
        :close-on-click-modal="false"
      >
        <!--showPermDialog控制窗口的显示与隐藏-->
        <!--permData就是要展示的数据-->
        <!--defaultProps：定义显示的字段的名称以及子属性显示的字段的名称-->
        <el-tree
          :data="permData"
          :props="defaultProps"
          default-expand-all
          show-checkbox
          check-strictly
          :default-checked-keys="selectedKeys"
          node-key="id"
          ref="permRef"
        ></el-tree>
        <template #footer>
          <el-row type="flex" justify="center">
            <el-col :span="6">
              <el-button type="primary" size="small" @click="setRolePermissions"
                >确定</el-button
              >
              <el-button size="small" @click="showPermDialog = false"
                >取消</el-button
              >
            </el-col>
          </el-row>
        </template>
      </el-dialog>
    </div>
  </div>
</template>
<script>
import {
  getAllRoles,
  getRolePermissions,
  setRolePermissionInfo,
} from "@/api/roleInfo";
import { getAllPermissions } from "@/api/permissions";
import { tranListToTreeData } from "@/utils/index";
import { onMounted, reactive, ref, toRefs } from "vue";
import { ElMessage } from "element-plus";
export default {
  name: "RoleInfoComp",
  setup() {
    const pages = reactive({
      pageIndex: 1,
      pageSize: 2,
    });
    const totalCount = ref(0);
    const showPermDialog = ref(false); // 控制权限分配窗口的显示与隐藏
    const permData = ref([]); // 存储的是所有权限。
    const selectedKeys = ref([]); // 存储了某个角色具有的权限编号
    const permRef = ref(); // 获取权限树的实例
    let rId = 0; // 存储了要分配权限的角色编号
    const defaultProps = {
      label: "permissionName",
      children: "children",
    };
    const list = ref([]);
    onMounted(() => {
      loadRoles();
    });
    const loadRoles = async () => {
      const { rows, total } = await getAllRoles(pages);
      list.value = rows;
      totalCount.value = total;
    };
    const handleCurrentPage = async () => {
      await loadRoles();
    };
    // 展示分配权限的窗口
    const showSetPermission = async (roleId) => {
      // 获取所有权限
      const result = await getAllPermissions();
      permData.value = tranListToTreeData(result, 0);
      // 获取要分配权限的角色以前具有的权限编号。
      const rolePermissonsIds = await getRolePermissions(roleId);
      selectedKeys.value = rolePermissonsIds[0];
      // console.log("rolePermissonsIds=", rolePermissonsIds);
      rId = roleId;
      showPermDialog.value = true;
    };
    // 完成角色权限的分配
    const setRolePermissions = async () => {
      const permissionIds = permRef.value.getCheckedKeys(); // 获取了在权限树中选择权限的编号，返回的是数组。
      const perIds = permissionIds.length > 0 ? permissionIds.join(",") : "0";
      try {
        await setRolePermissionInfo(rId, perIds);
        ElMessage({
          type: "success",
          message: "分配权限成功",
        });
        showPermDialog.value = false;
      } catch (error) {
        console.log(error.message);
      }

      // console.log("perIds==", perIds);
    };
    return {
      list,
      totalCount,
      ...toRefs(pages),
      handleCurrentPage,
      showSetPermission,
      showPermDialog,
      permData,
      defaultProps,
      selectedKeys,
      permRef,
      setRolePermissions,
    };
  },
};
</script>
