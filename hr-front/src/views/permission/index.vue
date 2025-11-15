<template>
  <div class="dashboard-container">
    <div class="app-container">
      <!-- 靠右的按钮 ,这里使用了前面封装的公共组件PageTools-->
      <PageTools>
        <template #after>
          <!--使用插槽-->
          <el-button
            type="primary"
            size="small"
            @click="showAddPermission(1, 0)"
            >添加权限</el-button
          >
        </template>
      </PageTools>
      <!-- 表格 -->
      <el-table border :data="permissionsList" row-key="id">
        <el-table-column
          align="center"
          label="权限名称"
          prop="permissionName"
        ></el-table-column>
        <el-table-column
          align="center"
          label="权限标识"
          prop="permissionCode"
        ></el-table-column>
        <el-table-column
          align="center"
          label="权限描述"
          prop="permissionDescription"
        ></el-table-column>
        <el-table-column align="center" label="操作">
          <template #default="scope">
            <el-button
              v-if="scope.row.permissionType === 1"
              @click="showAddPermission(2, scope.row.id)"
              >添加</el-button
            >
            <el-button>编辑</el-button>
            <el-button>删除</el-button>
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

      <!-- 新增窗口 -->
      <el-dialog title="新增权限" v-model="showAddDialog">
        <el-form label-width="120px" :model="formData">
          <el-form-item label="名称">
            <el-input v-model="formData.PermissionName" style="width: 90%" />
          </el-form-item>
          <el-form-item label="标识">
            <el-input v-model="formData.PermissionCode" style="width: 90%" />
          </el-form-item>
          <el-form-item label="描述">
            <el-input
              v-model="formData.PermissionDescription"
              style="width: 90%"
            />
          </el-form-item>
        </el-form>
        <template #footer>
          <el-row type="flex" justify="center">
            <el-col :span="6">
              <el-button size="small" @click="addPermssionOk">确定</el-button>
              <el-button
                type="primary"
                size="small"
                @click="showAddDialog = false"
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
import { onMounted, reactive, ref, toRefs } from "vue";
import { getPermissions, addPermissons } from "@/api/permissions";
import { tranListToTreeData } from "@/utils/index";
export default {
  name: "PermissionComp",
  setup() {
    const pages = reactive({
      pageIndex: 1,
      pageSize: 20,
    });
    const permissionsList = ref([]);
    const totalCount = ref(0);
    const showAddDialog = ref(false); // 控制添加权限窗口的展示与隐藏
    onMounted(() => {
      loadPermissionsList();
    });
    // 加载权限列表
    const loadPermissionsList = async () => {
      const { rows, total } = await getPermissions(pages);
      permissionsList.value = tranListToTreeData(rows, 0);
      console.log("permissionsList==", permissionsList.value);
      totalCount.value = total;
    };
    // 切换页码
    const handleCurrentPage = async () => {
      await loadPermissionsList(pages);
    };
    // 展示添加权限的窗口
    const showAddPermission = (type, pId) => {
      // type:表示的是添加的权限的类别（1:表示添加的是菜单权限（根权限），pId:表示所添加权限对应的父权限的编码）
      formData.permissionType = type;
      formData.ParentId = pId;
      showAddDialog.value = true;
    };
    const formData = reactive({
      PermissionName: "",
      PermissionCode: "",
      PermissionDescription: "",
      PermissionType: 1, // 权限的类型
      ParentId: 0, // 因为是树形结构，所以添加的权限属于哪个节点下
    });
    // 添加权限
    const addPermssionOk = async () => {
      await addPermissons(formData);
    };
    return {
      permissionsList,
      totalCount,
      ...toRefs(pages),
      handleCurrentPage,
      showAddPermission,
      showAddDialog,
      formData,
      addPermssionOk,
    };
  },
};
</script>
