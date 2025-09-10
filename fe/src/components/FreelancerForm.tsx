'use client';

import { useState } from 'react';
import { FaPlus, FaTimes } from 'react-icons/fa';

type FreelancerFormProps = {
  mode: 'create' | 'edit';
  initialData?: {
    name?: string;
    username?: string;
    email?: string;
    phoneNumber?: string;
    skillsets?: string[];
    hobbies?: string[];
  };
  onSubmit: (data: any) => void;
};

export default function FreelancerForm({ mode, initialData = {}, onSubmit }: FreelancerFormProps) {
  const [form, setForm] = useState({
    name: initialData.name || '',
    username: initialData.username || '',
    email: initialData.email || '',
    phoneNumber: initialData.phoneNumber || '',
    skillsets: initialData.skillsets || [],
    hobbies: initialData.hobbies || [],
  });

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setForm({ ...form, [e.target.name]: e.target.value });
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    onSubmit(form);
  };

  return (
    <form onSubmit={handleSubmit} className="space-y-6">
      <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
        {['name', 'username', 'email', 'phoneNumber'].map((field) => (
          <div key={field} className="col-span-1">
            <label htmlFor={field} className="block text-sm font-medium text-gray-700 dark:text-gray-300 capitalize mb-1">
              {field}
            </label>
            <input
              type="text"
              id={field}
              name={field}
              value={form[field as keyof typeof form]}
              onChange={handleChange}
              className="w-full px-4 py-2 border border-gray-300 rounded-md shadow-sm placeholder-gray-400 dark:bg-gray-700 dark:border-gray-600 dark:text-gray-200 focus:outline-none focus:ring-2 focus:ring-green-500 focus:border-green-500 transition-colors"
              required
            />
          </div>
        ))}
      </div>

      <TagInput
        label="Skillsets"
        values={form.skillsets}
        setValues={(vals) => setForm({ ...form, skillsets: vals })}
      />

      <TagInput
        label="Hobbies"
        values={form.hobbies}
        setValues={(vals) => setForm({ ...form, hobbies: vals })}
      />

      <div className="pt-4">
        <button
          type="submit"
          className="w-full bg-green-600 text-white font-semibold py-3 px-4 rounded-md shadow-lg hover:bg-green-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-green-500 transition-colors duration-200"
        >
          {mode === 'create' ? 'Create Freelancer' : 'Update Freelancer'}
        </button>
      </div>
    </form>
  );
}

function TagInput({
  label,
  values,
  setValues,
}: {
  label: string;
  values: string[];
  setValues: (vals: string[]) => void;
}) {
  const [input, setInput] = useState('');

  const handleAddTag = () => {
    const newTag = input.trim();
    if (newTag && !values.includes(newTag)) {
      setValues([...values, newTag]);
      setInput('');
    }
  };

  const handleKeyDown = (e: React.KeyboardEvent<HTMLInputElement>) => {
    if (e.key === 'Enter') {
      e.preventDefault();
      handleAddTag();
    }
  };

  const removeTag = (tag: string) => {
    setValues(values.filter((v) => v !== tag));
  };

  return (
    <div>
      <label className="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">
        {label}
      </label>
      <div className="flex flex-wrap gap-2 mb-2">
        {values.map((tag) => (
          <span
            key={tag}
            className="flex items-center gap-1 bg-green-100 text-green-800 dark:bg-green-800 dark:text-green-200 px-3 py-1 rounded-full text-sm font-medium shadow-sm"
          >
            {tag}
            <button
              type="button"
              onClick={() => removeTag(tag)}
              className="text-green-500 hover:text-green-700 dark:text-green-400 dark:hover:text-green-200 transition-colors"
            >
              <FaTimes size={12} />
            </button>
          </span>
        ))}
      </div>
      <div className="flex gap-2"> {/* Changed from <form> to <div> */}
        <input
          type="text"
          value={input}
          onChange={(e) => setInput(e.target.value)}
          onKeyDown={handleKeyDown}
          placeholder={`Add ${label.toLowerCase()} and press Enter`}
          className="flex-grow px-4 py-2 border border-gray-300 rounded-md shadow-sm placeholder-gray-400 dark:bg-gray-700 dark:border-gray-600 dark:text-gray-200 focus:outline-none focus:ring-2 focus:ring-green-500 focus:border-green-500 transition-colors"
        />
        <button
          type="button" // Changed to type="button" to prevent form submission
          onClick={handleAddTag}
          className="bg-green-500 text-white px-4 rounded-md shadow-sm hover:bg-green-600 transition-colors"
        >
          <FaPlus />
        </button>
      </div>
    </div>
  );
}
