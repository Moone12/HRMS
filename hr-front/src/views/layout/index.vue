<template>
  <div class="common-layout">
    <el-container class="el-container">
      <el-aside width="200px">
        <el-menu
          active-text-color="#ffd04b"
          background-color="#545c64"
          class="el-menu-vertical-demo"
          default-active="2"
          text-color="#fff"
        >
          <!-- v-for与v-if不能作用于同一个标签上 -->
          <template v-for="item in routes" :key="item.path">
            <el-menu-item index="2" v-if="!item.hidden && item.children">
              <el-icon>
                <SvgIcon :iconClass="item.children[0].meta.icon" />
              </el-icon>
              <span>
                <router-link :to="item.path">
                  {{ item.children[0].meta.title }}</router-link
                >
              </span>
            </el-menu-item>
          </template>
        </el-menu>
      </el-aside>
      <el-container>
        <el-header>
          <div class="header-div">
            <img src="@/assets/logo.png" alt="logo" />
            <span><router-link to="/">后台管理系统</router-link></span>
            <span style="font-size: 16px; color: red; float: right">{{
              $store.state.user.userInfo.userName
            }}</span>
            <img
              :src="imgUrl"
              style="width: 50px; height: 50px; float: right"
            />
            <el-button style="float: right" type="info" @click="logOut"
              >退出</el-button
            >
          </div>
        </el-header>
        <el-main>
          <router-view></router-view>
        </el-main>
      </el-container>
    </el-container>
  </div>
</template>

<script>
import { useStore } from "vuex";
import { useRouter } from "vue-router";
import { computed, ref } from "vue";

export default {
  name: "LayoutComp",
  setup() {
    const store = useStore();
    const router = useRouter();
    let routes = ref([]);
    routes = computed(() => {
      //return router.options.routes;
      return store.state.permission.routes;
    });

    const url = store.state.user.userInfo.photoUrl;
    const imgUrl = process.env.VUE_APP_BASE_API + url;
    const logOut = () => {
      ElMessageBox.confirm("确定要退出本系统吗?", "退出系统", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          // 退出系统
          store.dispatch("user/userLogOut");
          router.push("/login");
          ElMessage({
            type: "success",
            message: "退出成功",
          });
        })
        .catch(() => {
          ElMessage({
            type: "info",
            message: "取消退出",
          });
        });
    };
    return {
      imgUrl,
      logOut,
      routes,
    };
  },
};
</script>

<style>
.el-container {
  height: 1000px;
}
.el-aside {
  background-color: #333744;
}
.el-main {
  background-color: #eaedf1;
}
.el-header {
  background-color: #373d41;
  color: #fff;
  font-size: 20px;
}
a {
  text-decoration: none;
  color: #fff;
}

.header-div img {
  /* 让文字在图片中间对齐 */
  vertical-align: middle;
  width: 60px;
  height: 60px;
  margin-right: 10px;
}
.toggle-button {
  background-color: #4a5064;
  font-size: 10px;
  line-height: 24px;
  color: #fff;
  text-align: center;
  letter-spacing: 0.2em;
  cursor: pointer;
}
</style>
