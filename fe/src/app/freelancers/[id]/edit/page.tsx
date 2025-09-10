'use client';

import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import { useParams } from 'next/navigation';
import Link from 'next/link';
import FreelancerForm from '@/components/FreelancerForm';

const BASE_API_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5228';

export default function EditFreelancerPage() {
  const router = useRouter();
  const { id } = useParams();
  const [initialData, setInitialData] = useState<any>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    async function fetchFreelancer() {
      if (!id) return;

      try {
        const res = await fetch(`${BASE_API_URL}/freelancers/${id}`);
        if (!res.ok) {
          throw new Error('Failed to fetch freelancer');
        }
        const data = await res.json();
        setInitialData(data);
      } catch (err) {
        console.error('Fetch error:', err);
      } finally {
        setLoading(false);
      }
    }

    fetchFreelancer();
  }, [id]);

  const handleSubmit = async (data: any) => {
    try {
      const res = await fetch(`${BASE_API_URL}/freelancers/${id}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(data),
      });

      if (!res.ok) {
        throw new Error('Failed to update freelancer');
      }
      router.push('/freelancers');
    } catch (err) {
      console.error('Update error:', err);
      // You can add a toast notification or an error message here
    }
  };

  if (loading) {
    return <div className="min-h-screen flex items-center justify-center bg-gray-100 dark:bg-gray-900 text-gray-700 dark:text-gray-300">Loading...</div>;
  }

  if (!initialData) {
    return (
      <div className="min-h-screen flex flex-col items-center justify-center bg-gray-100 dark:bg-gray-900 text-center p-10">
        <div className="text-3xl font-bold text-red-600 dark:text-red-400 mb-4">
          Freelancer not found 😔
        </div>
        <p className="text-gray-600 dark:text-gray-400 mb-6">
          The freelancer you are looking for does not exist or has been removed.
        </p>
        <Link href="/freelancers" className="text-indigo-600 hover:underline dark:text-indigo-400 transition-colors">
          ← Return to Freelancer List
        </Link>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gray-100 dark:bg-gray-900 py-12 px-4 sm:px-6 lg:px-8">
      <div className="max-w-3xl mx-auto bg-white dark:bg-gray-800 p-8 rounded-xl shadow-lg">
        <div className="flex items-center justify-between mb-8">
          <h1 className="text-3xl font-extrabold text-gray-900 dark:text-white">
            Edit Freelancer
          </h1>
          <Link
            href="/freelancers"
            className="text-sm font-medium text-indigo-600 hover:text-indigo-500 dark:text-indigo-400 dark:hover:text-indigo-300 transition-colors duration-200"
          >
            ← Back to list
          </Link>
        </div>

        <FreelancerForm mode="edit" initialData={initialData} onSubmit={handleSubmit} />
      </div>
    </div>
  );
}