import { ref } from 'vue';
import { iamnc2020, iamncApi } from '@/api/modules/request';

export function useRoleHandler(formData, selectedRoles) {
  const roleList = ref([]);
  const roleListData = ref([]);
  const selectedRoleList = ref([]);

  const onRoleKindChange = () => {
    roleList.value = formData.roleKind
      ? roleListData.value.filter(item => item.roleKind === formData.roleKind)
      : roleListData.value;
  };

  // 取得角色列表
  const getRoleList = async () => {
    try {
      const params = {
        SystemId: formData.systemId,
        BranchCode: formData.branchCode,
        UserId: formData.applyerId,
        OuId: formData.applyerOuId,
        RoleKind: formData.roleKind
      };
      const response = await iamncApi.getUserRoleMapping(params);

      if (response.success) {
        if (response.data != null) {
          const options = response.data.map(item => ({
            value: item.roleId,
            label: item.label,
            roleKind: item.roleKind,
            applyMark: item.applyMark,
            authMark: item.authMark,
            isAccessRestricted: item.isAccessRestricted
          }));

          roleList.value = options;
          roleListData.value = options;
        }
      }
    } catch (error) {
      console.error(error);
    }
  };

  const getAuthorizedRoles = async () => {
    try {
      const params = {
        SystemId: formData.systemId,
        BranchCode: formData.branchCode,
        UserId: formData.applyerId
      };
      const response = await iamnc2020.getAuthorizedRoles(params);

      const result = response.data;
      if (result.success) {
        if (result.data != null) {
          roleList.value = result.data.map(item => ({
            value: item.roleId,
            label: item.label
          }));
        } else {
          console.error(result.message);
        }
      }
      return result.data;
    } catch (error) {
      console.error('getAuthorizedRoles failed', error);
    }
  };

  const queryRoleFunMaping = async selectedRoleList => {
    try {
      // Ensure selectedRoleList.value is an array
      if (
        !selectedRoleList.value ||
        !Array.isArray(selectedRoleList.value) ||
        selectedRoleList.value.length === 0
      ) {
        return;
      }
      const params = {
        SystemId: formData.systemId,
        RoleIds: selectedRoleList.value.map(item => item.value)
      };
      const response = await iamnc2020.queryRoleFunMapping(params);

      if (response.success && response.data && response.data.length > 0) {
        return response.data;
      } else {
        console.error(` queryRoleFunMapping : ${response.message}`);
      }
    } catch (error) {
      console.error('queryRoleFunMaping 查詢角色與功能對照功能錯誤', error);
    }
  };

  const queryFunPermission = async selectedRoleList => {
    try {
      // Ensure selectedRoleList.value is an array
      if (
        !selectedRoleList.value ||
        !Array.isArray(selectedRoleList.value) ||
        selectedRoleList.value.length === 0
      ) {
        return;
      }

      const params = {
        SystemId: formData.systemId,
        RoleIds: selectedRoleList.value.map(item => item.value)
      };
      const response = await iamnc2020.queryFunPermission(params);

      if (response.success && response.data) {
        return response.data;
      } else {
        console.error(` queryFunPermission : ${response.message}`);
      }
    } catch (error) {
      console.error('queryFunPermission 查詢權利功能錯誤', error);
    }
  };

  return {
    roleList,
    selectedRoleList,
    onRoleKindChange,
    getRoleList,
    getAuthorizedRoles,
    queryRoleFunMaping,
    queryFunPermission
  };
}
