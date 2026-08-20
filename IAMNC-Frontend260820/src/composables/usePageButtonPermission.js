import { computed } from 'vue';
import { useRoute } from 'vue-router';

export function usePageButtonPermission() {
  const route = useRoute();

  const buttonPermissions = computed(() => {
    return (route.meta.permissionsInfo || []).map((str) => String(str).toUpperCase());
  });

  // return false 表示沒有該權限
  const allowed = (btnFuntionName) => {
    return buttonPermissions.value.includes(String(btnFuntionName).toUpperCase());
  };

  // return true 表示無操作權限 Button 將會無法操作(Disabled)
  const btnPermission = (btnFuntionName) => {
    return !allowed(btnFuntionName);
  };

  return {
    buttonPermissions,
    allowed,
    btnPermission
  };
}
