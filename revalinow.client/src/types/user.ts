export type User = {
  id: string;
  email: string;
  isEmailConfirmed: boolean;
  firstName: string;
  lastName: string;
  birthDate: string;
  streetName: string;
  houseNumber: string;
  houseNumberSuffix?: string;
  phoneNumber: string;
  oldId?: string;
  roles: string[];
};



