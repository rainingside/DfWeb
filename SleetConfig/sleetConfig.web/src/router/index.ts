import { createRouter as CreateRouter, createWebHistory as CreateWebHistory  } from 'vue-router'
import { UserStore } from '@/stores/UserStore'

const Router = CreateRouter({
  history: CreateWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      redirect: '/login'
    },
    {
      path: '/login',
      name: 'login',
      component: () => import('../views/LoginView.vue')
    },
    {
      path: '/home',
      name: 'home',
      component: () => import('@/views/HomeView.vue'),
      meta: { requiresAuth : true}, //此页面需要认证登录,
      children: [
        {
          path: 'appManage',
          name: 'appManage',
          component: () => import('@/views/AppManageView.vue'),
          meta: { requiresAuth : true}
        },
        {
          path: 'kvManage',
          name: 'kvManage',
          component: () => import('@/views/KvManageView.vue'),
          meta: { requiresAuth : true}
        },
        {
          path: 'resetPassword',
          name: 'resetPassword',
          component: () => import('@/views/ResetPassword.vue'),
          meta: { requiresAuth : true} //此页面需要认证登录,
        },
      ]
    },
    {
      path: '/about',
      name: 'about',
      component: () => import('@/views/AboutView.vue'),
    }
  ],
})

//全局路由前置守卫 -> 未登录跳转到登录页面
Router.beforeEach((to, from, next) => {
  const userStore = UserStore()
  const isLogin = userStore.IsLogin()
  if(to.matched.some(record => record.meta.requiresAuth) && !isLogin)
  {
    next({name:'login'})
  }
  else
  {
    next()
  }
})

/*重定向至登录界面
*/
export function RedirectToLogin() {
  Router.push('/login');
}

export function RedirectToHome() {
  Router.push('/home');
}

export function RedirectToWelcome() {
  Router.push('/home/appManage')
}


export default Router
