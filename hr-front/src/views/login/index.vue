<template>
  <div class="login-container">
    <el-form
      class="login-form"
      :model="loginForm"
      :rules="rules"
      ref="ruleFormRef"
    >
      <div class="title-container">
        <h3 class="title">
          <!-- <img src="@/assets/common/login-logo.png" alt="" /> -->
        </h3>
      </div>
      <el-form-item prop="mobile">
        <el-input
          placeholder="请输入手机号"
          type="text"
          v-model="loginForm.mobile"
          tabindex="1"
        />
      </el-form-item>

      <el-form-item prop="password">
        <el-input
          placeholder="请输入密码"
          name="password"
          type="password"
          tabindex="2"
          v-model="loginForm.password"
          @keyup.enter="submit(ruleFormRef)"
        />
      </el-form-item>

      <el-button
        class="loginBtn"
        type="primary"
        style="width: 100%; margin-bottom: 30px"
        @click="submit(ruleFormRef)"
        :loading="loading"
        >登录</el-button
      >
      <div class="tips">
        <span style="margin-right: 20px">账号: 13811111111</span>
        <span> 密码: 123</span>
      </div>
    </el-form>
  </div>
</template>
<script>
import { reactive, ref } from "vue";
import { validMobile } from "@/utils/validate";
import { useStore } from "vuex";
import { useRouter } from "vue-router";
export default {
  name: "LoginComp",
  setup() {
    const ruleFormRef = ref();
    const store = useStore();
    const router = useRouter();
    const loading = ref(false); // 控制登录按钮的loading状态
    // 定义表单数据
    const loginForm = reactive({
      mobile: "",
      password: "",
    });

    // 手机号码格式验证
    const validatePhone = (rule, value, callback) => {
      // console.log("value==", value);
      // console.log("rule==", rule);
      // console.log("callback=", callback);
      if (validMobile(value)) {
        callback();
      } else {
        callback(new Error("手机号码格式错误!!"));
      }
    };

    // 定义表单校验规则
    const rules = reactive({
      mobile: [
        {
          required: true,
          message: "请输入手机号码",
          trigger: "blur",
        },
        { validator: validatePhone, trigger: "blur" },
      ],
      password: [
        {
          required: true,
          message: "请输入密码",
          trigger: "blur",
        },
        { min: 6, max: 12, message: "密码长度在6-12位", trigger: "blur" },
      ],
    });
    const submit = (formEl) => {
      if (!formEl) return;
      // 调用el-form组件对象中的validate方法对表单中的数据再次按照前面配置的验证规则对数据进行验证
      // 如果表单中输入的数据符合定义的验证规则，参数valid返回值为true.
      formEl.validate(async (valid) => {
        if (valid) {
          const userLoginForm = {
            userPassword: loginForm.password,
            userPhone: loginForm.mobile,
          };
          try {
            loading.value = true; // 开启loading效果
            // 调用vuex中的user模块中的actions选项中的userLoginAsync方法，发送登录请求
            await store.dispatch("user/userLoginAsync", userLoginForm);
            localStorage.setItem("userPhone", userLoginForm.userPhone); // 存储了登录成功的用户的手机号码
            router.push("/");
          } catch (error) {
            console.log(error);
          } finally {
            loading.value = false; // 关闭loading效果
          }
        } else {
          ElMessage.error("数据格式有误!!");
        }
      });
    };

    return {
      loginForm,
      submit,
      rules,
      ruleFormRef,
      loading,
    };
  },
};
</script>
<style lang="scss" scoped>
$bg: #2d3a4b;
$dark_gray: #889aa4;
$light_gray: #eee;

.login-container {
  min-height: 100%;
  width: 100%;
  background-color: $bg;
  overflow: hidden;
  background-image: url("~@/assets/common/login.jpg"); // 设置背景图片，注意：如需要在样式表中使用**`@`**别名的时候，需要在@前面加上一个**`~`**符号，否则不识别
  background-position: center; // 将图片位置设置为充满整个屏幕

  .login-form {
    position: relative;
    width: 520px;
    max-width: 100%;
    padding: 160px 35px 0;
    margin: 0 auto;
    overflow: hidden;
  }

  .el-form-item {
    border: 1px solid rgba(255, 255, 255, 0.1);
    background: rgba(255, 255, 255, 0.7); // 输入登录表单的背景色
    border-radius: 5px;
    color: #454545;
  }

  .el-form-item__error {
    color: #fff;
  }

  .loginBtn {
    background: #407ffe;
    height: 64px;
    line-height: 32px;
    font-size: 24px;
  }

  .tips {
    font-size: 14px;
    color: #fff;
    margin-bottom: 10px;

    span {
      &:first-of-type {
        margin-right: 16px;
      }
    }
  }

  .title-container {
    position: relative;

    .title {
      font-size: 26px;
      color: $light_gray;
      margin: 0px auto 40px auto;
      text-align: center;
      font-weight: bold;
    }
  }

  .show-pwd {
    position: absolute;
    right: 10px;
    top: 7px;
    font-size: 16px;
    color: $dark_gray;
    cursor: pointer;
    user-select: none;
  }
}
</style>
