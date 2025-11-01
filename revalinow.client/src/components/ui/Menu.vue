<script setup lang="ts">
import { computed, onMounted } from 'vue';
import MenuItem from "@/components/ui/MenuItem.vue";
import MenuLink from "@/components/ui/MenuLink.vue";
import {LogOut, LoaderCircle} from "lucide-vue-next";

import {useAuthStore} from "@/stores/auth-store.ts";
import {useRouter} from "vue-router";
import {useUserStore} from "@/stores/user-store.ts";

const authStore = useAuthStore();
const userStore = useUserStore();
const router = useRouter();

// Computed property that updates reactively when user changes
const initials = computed(() => {
  const user = userStore.currentUser;
  if (!user) return '';
  return `${user.firstName.charAt(0)}${user.lastName.charAt(0)}`.toUpperCase();
});

// Load user data on component mount
onMounted(async () => {
  try {
    await userStore.getUser();
  } catch (e) {
    console.error('Failed to load user', e);
  }
});
</script>

<template>
  <aside class="w-1/6 m-4 bg-base-100 rounded-box flex flex-col">
    <ul class="menu menu-vertical gap-1 w-full h-full">
      <MenuLink to="/" label="RevaliNow" class="text-base-content text-xl" isTitle />
      <MenuLink to="/" label="Dashboard" />
      <MenuLink to="/oefeningen" label="Mijn Oefeningen" />
      <MenuLink to="/pijnmonitoring" label="Pijnmonitoring" />
      <MenuLink to="/activiteiten" label="Activiteiten" />
      <MenuLink to="/afspraken" label="Mijn Afspraken" />
      <MenuItem end>
        <button @click="authStore.logout(router)">
          <LogOut class="w-5 h-5" />
          Log Uit
        </button>
      </MenuItem>
    </ul>
    <div class="flex items-center gap-3 min-w-0 p-4 max-w-full">
      <div class="bg-base-200 w-10 h-10 flex items-center justify-center text-xl rounded-lg flex-shrink-0">
        {{ initials }}
        <LoaderCircle v-if="userStore.loading" class="inline-block animate-spin w-4 h-4" />
      </div>
      <div class="min-w-0 flex-1">
        <div class="font-bold truncate">
          {{ userStore.fullName }}
        </div>
        <div class="text-sm text-base-content/70 truncate">
          {{ userStore.currentUser ? userStore.currentUser.email : '' }}
        </div>
      </div>
    </div>
  </aside>
</template>

<style scoped>
</style>
