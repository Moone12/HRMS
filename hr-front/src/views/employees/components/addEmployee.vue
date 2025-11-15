<template>
  <el-dialog title="新增员工" v-model="visible">
    <!-- 表单 -->
    <el-form label-width="120px" :model="formData" :rules="rules" ref="formRef">
      <el-form-item label="姓名" prop="UserName">
        <el-input
          style="width: 50%"
          placeholder="请输入姓名"
          v-model="formData.UserName"
        />
      </el-form-item>
      <el-form-item label="手机" prop="UserPhone">
        <el-input
          style="width: 50%"
          placeholder="请输入手机号"
          v-model="formData.UserPhone"
        />
      </el-form-item>
      <el-form-item label="密码" prop="UserPassword">
        <el-input
          style="width: 50%"
          placeholder="请输入密码"
          v-model="formData.UserPassword"
        />
      </el-form-item>
      <el-form-item label="入职时间" prop="CreateTime">
        <el-date-picker
          style="width: 50%"
          placeholder="请选择入职时间"
          v-model="formData.CreateDate"
        />
      </el-form-item>
      <el-form-item label="邮箱" prop="UserEmail">
        <el-input
          style="width: 50%"
          placeholder="请输入邮箱"
          v-model="formData.UserEmail"
        />
      </el-form-item>
      <el-form-item label="部门" prop="DepartmentName">
        <el-input
          style="width: 50%"
          placeholder="请选择部门"
          v-model="formData.DepartmentName"
          @focus="getDepartments"
        />
      </el-form-item>
      <el-tree
        v-if="showTree"
        :data="treeData"
        :props="{ label: 'departmentName' }"
        v-loading="loading"
        :default-expand-all="true"
        @node-click="selectNode"
      >
      </el-tree>
      <el-form-item label="转正时间" prop="UpdateTime">
        <el-date-picker
          style="width: 50%"
          placeholder="请选择转正时间"
          v-model="formData.EditDate"
        />
      </el-form-item>
      <el-form-item label="性别">
        <el-radio-group class="ml-4" v-model="formData.Gender">
          <el-radio value="0" size="large">男</el-radio>
          <el-radio value="1" size="large">女</el-radio>
        </el-radio-group>
      </el-form-item>
    </el-form>
    <!-- footer插槽 -->
    <template #footer>
      <el-row type="flex" justify="center">
        <el-col :span="6">
          <el-button size="small">取消</el-button>
          <el-button type="primary" size="small" @click="handleOk(formRef)"
            >确定</el-button
          >
        </el-col>
      </el-row>
    </template>
  </el-dialog>
</template>
<script>
import { reactive, ref, watch } from "vue";
import { getDeparments } from "@/api/department";
import { tranListToTreeData } from "@/utils";
import { createEmployess } from "@/api/user";
export default {
  name: "AddEmployee",
  props: {
    showAddDialog: {
      type: Boolean,
      default: false,
    },
  },
  setup(props, { emit }) {
    const visible = ref(false);
    const showTree = ref(false); // 控制部门树的显示与隐藏
    const treeData = ref([]); // 部门信息
    const loading = ref(false); // 加载部门树时，loading效果
    const formRef = ref();
    const formData = reactive({
      UserName: "",
      UserPhone: "",
      UserPassword: "",
      UserEmail: "",
      Gender: "",
      DepartmentName: "",
      CreateDate: "",
      EditDate: "",
    });
    // 表单校验
    const rules = reactive({
      UserName: [
        { required: true, message: "用户姓名不能为空", trigger: "blur" },
        {
          min: 1,
          max: 16,
          message: "用户姓名为1-16位",
        },
      ],
      UserPhone: [
        { required: true, message: "手机号不能为空", trigger: "blur" },
        {
          pattern: /^1[3-9]\d{9}$/,
          message: "手机号格式不正确",
          trigger: "blur",
        },
      ],
      UserPassword: [
        { required: true, message: "密码不能为空", trigger: "blur" },
      ],
      UserEmail: [{ required: true, message: "邮箱不能为空", trigger: "blur" }],
      DepartmentName: [
        { required: true, message: "部门不能为空", trigger: "change" },
      ],
      CreateDate: [{ required: true, message: "入职时间", trigger: "blur" }],
      EditDate: [{ required: true, message: "转正时间", trigger: "blur" }],
    });
    watch(
      () => props.showAddDialog,
      (newValue, oldValue) => {
        visible.value = newValue;
      }
    );
    // 获取部门信息
    const getDepartments = async () => {
      loading.value = true;
      const result = await getDeparments();
      treeData.value = tranListToTreeData(result, 0);
      showTree.value = true;
      loading.value = false;
    };
    // 单击树中的节点时调用的方法
    const selectNode = (node) => {
      // console.log("node=", node.departmentName);
      formData.DepartmentName = node.departmentName;
      showTree.value = false;
    };
    // 添加员工信息
    const handleOk = (formEl) => {
      if (!formEl) {
        return;
      }
      formEl.validate(async (valid) => {
        if (valid) {
          try {
            await createEmployess(formData);
            // 关闭窗口
            emit("closeDaialogEvent");
            // 重新加载用户表格
            emit("reloadDataEvent");
          } catch (error) {
            console.log(error.message);
          }
        }
      });
    };
    return {
      visible,
      formData,
      rules,
      getDepartments,
      treeData,
      showTree,
      loading,
      selectNode,
      handleOk,
      formRef,
    };
  },
};
</script>
