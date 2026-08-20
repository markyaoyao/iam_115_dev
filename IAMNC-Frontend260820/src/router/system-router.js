import DefaultLayout from '../layouts/DefaultLayout.vue';

const routes = [
  {
    path: '/login',
    name: 'login',
    component: () => import('../views/auth/login/index.vue')
  },
  {
    path: '/login_fail',
    name: 'LoginViewPinFail',
    component: () => import('../views/auth/login/LoginADValidFailCard.vue')
  },
  {
    path: '/:pathMatch(.*)',
    name: 'not-found',
    component: () => import('@/views/errorPage/404.vue')
  },
  {
    path: '/',
    name: 'layout',
    redirect: '/main',
    component: DefaultLayout,
    children: [
      {
        path: 'main',
        component: () => import('../views/home/index.vue'),
        name: 'Main',
        meta: { title: '公告事項' }
        // requiresAuth: true
      }
    ]
  }
];

export default routes;
