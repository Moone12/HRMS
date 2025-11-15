<template>
  <!-- 新增部门的弹层 -->
  <el-dialog
    :title="showTitle"
    v-model="visiable"
    :close-on-click-modal="false"
    @close="closeDialogFn"
  >
    <!-- 表单组件  el-form   label-width设置label的宽度   -->
    <!-- 匿名插槽 -->
    <el-form
      label-width="120px"
      :model="formData"
      :rules="formRules"
      ref="formRef"
    >
      <el-form-item label="部门名称" prop="departmentName">
        <el-input
          style="width: 80%"
          placeholder="1-50个字符"
          v-model="formData.departmentName"
        />
      </el-form-item>
      <el-form-item label="部门编码" prop="departmentCode">
        <el-input
          style="width: 80%"
          placeholder="1-50个字符"
          v-model="formData.departmentCode"
        />
      </el-form-item>
      <el-form-item label="部门负责人" prop="manager">
        <el-select
          @focus="loadUserSimpleInfo"
          style="width: 80%"
          placeholder="请选择"
          v-model="formData.manager"
        >
          <el-option
            v-for="item in userSimples"
            :key="item.id"
            :label="item.userName"
            :value="item.id + ':' + item.userName"
          >
          </el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="部门介绍" prop="departmentDescription">
        <el-input
          style="width: 80%"
          placeholder="1-300个字符"
          type="textarea"
          :rows="3"
          v-model="formData.departmentDescription"
        />
      </el-form-item>
    </el-form>
    <!-- el-dialog有专门放置底部操作栏的 插槽  具名插槽 -->
    <template #footer>
      <el-row type="flex" justify="center">
        <!-- 列被分为24 -->
        <el-col :span="6">
          <el-button type="primary" size="small" @click="handleOk(formRef)"
            >确定</el-button
          >
          <el-button size="small">取消</el-button>
        </el-col>
      </el-row>
    </template>
  </el-dialog>
</template>

<script>
import { ref, watch, reactive, computed } from "vue";
import { getDeparments } from "@/api/department";
import { getSimpleUser } from "@/api/user";
import {
  createDepartment,
  getDepartmentById,
  updateDeparment,
} from "@/api/department";
export default {
  name: "AddDepartment",
  props: {
    dialogVisible: {
      type: Boolean,
      default: false,
    },
    // 接收父组件传递过来的部门信息
    treeNode: {
      type: Object,
      //required: true,
    },
  },
  setup(props, { emit }) {
    const visiable = ref(false);
    const formRef = ref(); // 获取表单组件示例
    const userSimples = ref([]);
    const showTitle = computed(() => {
      return formData.id ? "编辑部门" : "新增部门";
    });
    // 监视 props.dialogVisible值的变化，从而修改visiable，控制窗口的显示与隐藏。
    watch(
      () => props.dialogVisible,
      (newValue, oldValue) => {
        visiable.value = newValue;
      }
    );
    const formData = reactive({
      departmentName: "", // 部门名称
      departmentCode: "", // 部门编码
      manager: "", // 部门管理者
      departmentDescription: "", // 部门介绍
      id: "", // 部门编号（通过该属性，用来判断是添加部门的操作还是更新部门操作）
      parentId: "",
    });
    // 发送请求，获取要编辑的部门的信息。
    const loadEditDepartment = async (id) => {
      const department = await getDepartmentById(id);
      formData.departmentCode = department.departmentCode;
      formData.departmentDescription = department.departmentDescription;
      formData.departmentName = department.departmentName;
      formData.manager = department.manager;
      formData.id = department.id;
      formData.parentId = department.parentId;
    };
    // 校验部门名称在同级下是否有同名的.
    const validateNameRepeater = async (rule, value, callback) => {
      // value：在文本框中输入的部门名称.
      // 获取所有部门信息。
      const result = await getDeparments();
      let isRepeater = false;
      if (formData.id) {
        // 在更新部门时，判断输入的部门名称，在同级下是否有重名的。
        isRepeater = result
          .filter(
            (item) =>
              item.parentId === formData.parentId && item.id !== formData.id
          )
          .some((item) => item.departmentName === value);
      } else {
        // 获取的是所单击添加子部门菜单对应的部门下面的所有子部门，
        // 并且判断该部门下面是否有同名的部门。
        isRepeater = result
          .filter((item) => item.parentId === props.treeNode.id)
          .some((item) => item.departmentName === value);
      }

      isRepeater ? callback(`该部门下面已经有${value}部门了`) : callback();
    };
    // 校验部门编码
    const validateCodeRepeater = async (rule, value, callback) => {
      // 获取所有部门信息。
      const result = await getDeparments();
      let isRepeater = false;
      if (formData.id) {
        // 更新时，校验部门编码
        isRepeater = result.some(
          (item) => item.departmentCode === value && item.id !== formData.id
        );
      } else {
        // 添加部门时，校验部门编码
        isRepeater = result.some((item) => item.departmentCode === value);
      }

      isRepeater ? callback(`部门中已经有${value}编码的部门了`) : callback();
    };
    // 定义验证规则
    const formRules = reactive({
      departmentName: [
        { required: true, message: "部门名称不能为空", trigger: "blur" },
        { min: 1, max: 50, message: "部门名称要求1-50个字符", trigger: "blur" },
        { validator: validateNameRepeater, trigger: "blur" },
      ],
      departmentCode: [
        { required: true, message: "部门编码不能为空", trigger: "blur" },
        { min: 1, max: 50, message: "部门编码要求1-50个字符", trigger: "blur" },
        { validator: validateCodeRepeater, trigger: "blur" },
      ],
      manager: [
        { required: true, message: "部门负责人不能为空", trigger: "blur" },
      ],
      departmentDescription: [
        { required: true, message: "部门介绍不能为空", trigger: "blur" },
        {
          trigger: "blur",
          min: 1,
          max: 300,
          message: "部门介绍要求1-300个字符",
        },
      ],
    });
    // 关闭窗口
    const closeDialogFn = () => {
      emit("closeAddDaialogEvent");
      // console.log("formRef==", formRef);
      if (formRef) {
        console.log("formRef");
        formRef.value.resetFields(); // 在关闭窗口的时候清空验证状态（重置表单）。
        formData.id = "";
      }
    };
    // 获取用户的部分信息，用来填充下拉框.
    const loadUserSimpleInfo = async () => {
      userSimples.value = await getSimpleUser();
    };
    // 新增部门或更新部门
    const handleOk = (formEl) => {
      if (!formEl) return;
      formEl.validate(async (valid) => {
        if (valid) {
          try {
            if (formData.id) {
              // 更新部门
              await updateDeparment(formData);
            } else {
              // 发送请求，实现部门添加
              await createDepartment({
                ...formData,
                parentId: props.treeNode.id,
              });
            }

            // 关闭窗口
            emit("closeAddDaialogEvent");
            // 让部门树重新加载，展示最新的部门信息
            emit("deparmentCompletedEvent");
          } catch (error) {
            console.log(error.message);
          }
        } else {
          ElMessage.error("数据格式有误!!");
        }
      });
    };
    return {
      visiable,
      closeDialogFn,
      formData,
      formRules,
      formRef,
      loadUserSimpleInfo,
      userSimples,
      handleOk,
      loadEditDepartment,
      showTitle,
    };
  },
};
</script>
