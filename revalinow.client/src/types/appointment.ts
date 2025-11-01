export type AppointmentDto = {
  id: number;
  date: string;
  durationInMinutes: number;
  appointmentType: string;
  patientId: string;
  revalidationDoctorId: string;
  status: string;
};

